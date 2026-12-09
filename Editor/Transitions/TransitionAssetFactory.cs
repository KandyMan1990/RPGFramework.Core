using System;
using RPGFramework.Core.Transitions;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RPGFramework.Core.Editor
{
    /// <summary>A new transition for the Transition Database's list, of any type the project has, Core's or a game's.</summary>
    internal sealed class TransitionAssetFactory : IListedAssetFactory
    {
        private const string FOLDER    = "Assets/RPG Framework/Transitions";
        private const string EXTENSION = ".asset";

        private readonly Type[]   m_Types;
        private readonly string[] m_Kinds;

        internal TransitionAssetFactory()
        {
            TypeCache.TypeCollection all = TypeCache.GetTypesDerivedFrom<TransitionAsset>();

            int count = 0;

            for (int i = 0; i < all.Count; i++)
            {
                if (!all[i].IsAbstract)
                {
                    count++;
                }
            }

            m_Types = new Type[count];

            int next = 0;

            for (int i = 0; i < all.Count; i++)
            {
                if (!all[i].IsAbstract)
                {
                    m_Types[next++] = all[i];
                }
            }

            Array.Sort(m_Types, (a, b) => string.CompareOrdinal(a.Name, b.Name));

            m_Kinds = new string[count];

            for (int i = 0; i < count; i++)
            {
                m_Kinds[i] = ObjectNames.NicifyVariableName(m_Types[i].Name);
            }
        }

        string[] IListedAssetFactory.Kinds => m_Kinds;

        string IListedAssetFactory.Folder => FOLDER;

        string IListedAssetFactory.Extension(int kind) => EXTENSION;

        string IListedAssetFactory.NewName(int kind) => m_Types[kind].Name;

        Object IListedAssetFactory.Create(int kind, string path)
        {
            ScriptableObject asset = ScriptableObject.CreateInstance(m_Types[kind]);

            AssetDatabase.CreateAsset(asset, path);

            return asset;
        }
    }
}
