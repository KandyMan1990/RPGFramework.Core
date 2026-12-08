using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RPGFramework.Core.Editor
{
    /// <summary>The project's assets through the asset database.</summary>
    internal sealed class ProjectAssets : IProjectAssets
    {
        private const string FOLDER = "Assets";

        string[] IProjectAssets.PathsOf(Type type)
        {
            // A search by type name also finds a type of that name in another namespace.
            string[] guids = AssetDatabase.FindAssets("t:" + type.Name, new[] { FOLDER });

            int count = 0;

            for (int i = 0; i < guids.Length; i++)
            {
                if (IsOfType(guids[i], type))
                {
                    count++;
                }
            }

            string[] paths = new string[count];
            int      next  = 0;

            for (int i = 0; i < guids.Length; i++)
            {
                if (IsOfType(guids[i], type))
                {
                    paths[next++] = AssetDatabase.GUIDToAssetPath(guids[i]);
                }
            }

            Array.Sort(paths, string.CompareOrdinal);

            return paths;
        }

        Object IProjectAssets.Load(string path, Type type) => AssetDatabase.LoadAssetAtPath(path, type);

        bool IProjectAssets.Create(Type type, string title)
        {
            CreateAssetMenuAttribute menu = type.GetCustomAttribute<CreateAssetMenuAttribute>();
            string                   name = string.IsNullOrEmpty(menu?.fileName) ? title : menu.fileName;
            string                   path = EditorUtility.SaveFilePanelInProject("Create " + title, name, "asset", "Where to save the project's " + title);

            if (string.IsNullOrEmpty(path))
            {
                return false;
            }

            AssetDatabase.CreateAsset(ScriptableObject.CreateInstance(type), path);
            AssetDatabase.SaveAssets();

            return true;
        }

        private static bool IsOfType(string guid, Type type) => AssetDatabase.GetMainAssetTypeAtPath(AssetDatabase.GUIDToAssetPath(guid)) == type;
    }
}
