using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The project's scripts, and the engine's classes through Unity's own table of their numbers. The table is internal to
    /// Unity, with no public call that reads it, so one a later Unity has moved fails the build rather than leave its
    /// classes out unseen.
    /// </summary>
    internal sealed class UnityTypes : IUnityTypes
    {
        private const string TABLE  = "UnityEditor.UnityType";
        private const string FIND   = "FindTypeByPersistentTypeID";
        private const string NAME   = "name";
        private const string ENGINE = "UnityEngine";

        private const BindingFlags FLAGS = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        private readonly Dictionary<string, Type> m_Engine;
        private readonly MethodInfo               m_Find;
        private readonly PropertyInfo             m_Name;

        internal UnityTypes()
        {
            Type table = typeof(EditorWindow).Assembly.GetType(TABLE);

            m_Find   = table?.GetMethod(FIND, FLAGS, null, new[] { typeof(int) }, null);
            m_Name   = table?.GetProperty(NAME, FLAGS);
            m_Engine = EngineTypes();

            if (m_Find == null || m_Name == null)
            {
                throw new BuildFailedException($"What the asset bundles use cannot be kept in the build: Unity {Application.unityVersion} has no {TABLE}.{FIND} or no {NAME} on what it returns, which {nameof(UnityTypes)} reads the engine's classes from.");
            }
        }

        Type IUnityTypes.OfScript(string guid, long fileId)
        {
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GUIDToAssetPath(guid));

            for (int i = 0; i < assets.Length; i++)
            {
                MonoScript script = assets[i] as MonoScript;

                if (script != null && AssetDatabase.TryGetGUIDAndLocalFileIdentifier(script, out string _, out long id) && id == fileId)
                {
                    return script.GetClass();
                }
            }

            return null;
        }

        Type IUnityTypes.OfClass(int number)
        {
            object found = m_Find.Invoke(null, new object[] { number });

            if (found == null)
            {
                throw new BuildFailedException($"What the asset bundles use cannot be kept in the build: Unity {Application.unityVersion} knows no class numbered {number}, which a bundle's manifest names. Rebuild the bundles.");
            }

            m_Engine.TryGetValue((string)m_Name.GetValue(found), out Type type);

            return type;
        }

        private static Dictionary<string, Type> EngineTypes()
        {
            TypeCache.TypeCollection types  = TypeCache.GetTypesDerivedFrom<Object>();
            Dictionary<string, Type> engine = new Dictionary<string, Type>();

            for (int i = 0; i < types.Count; i++)
            {
                Type type = types[i];

                // A script of Unity's can share an engine class's name, as text's own TextAsset does.
                if (type.Assembly.GetName().Name.StartsWith(ENGINE, StringComparison.Ordinal)
                 && !type.IsSubclassOf(typeof(MonoBehaviour))
                 && !type.IsSubclassOf(typeof(ScriptableObject)))
                {
                    engine[type.Name] = type;
                }
            }

            return engine;
        }
    }
}
