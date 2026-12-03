using System;
using System.Collections.Generic;
using UnityEditor;

namespace RPGFramework.Core.Editor
{
    /// <summary>The items, and their kinds, a script or a picker can name, for anything that stores a name's hash.</summary>
    public interface IItemNames
    {
        /// <summary>Every item in the project's item database, each once, sorted.</summary>
        IReadOnlyList<string> Names { get; }

        /// <summary>Every kind the project's item database declares, each once, in its order.</summary>
        IReadOnlyList<string> Kinds { get; }
    }

    /// <summary><see cref="IItemNames" /> read from the project's item database as it is made.</summary>
    public sealed class ItemNames : IItemNames
    {
        private readonly List<string> m_Names;
        private readonly List<string> m_Kinds;

        public ItemNames()
        {
            m_Names = new List<string>();
            m_Kinds = new List<string>();

            string[] paths = ItemExport.ProjectDatabasePaths();

            for (int i = 0; i < paths.Length; i++)
            {
                ItemDatabaseAsset database = AssetDatabase.LoadAssetAtPath<ItemDatabaseAsset>(paths[i]);

                if (database == null)
                {
                    continue;
                }

                IReadOnlyList<ItemKindEntry> kinds = database.Kinds;
                IReadOnlyList<ItemEntry>     items = database.Items;

                for (int j = 0; j < kinds.Count; j++)
                {
                    string kind = kinds[j].Name;

                    if (!string.IsNullOrEmpty(kind) && !m_Kinds.Contains(kind))
                    {
                        m_Kinds.Add(kind);
                    }
                }

                for (int j = 0; j < items.Count; j++)
                {
                    string name = items[j].Name;

                    if (!string.IsNullOrEmpty(name) && !m_Names.Contains(name))
                    {
                        m_Names.Add(name);
                    }
                }
            }

            m_Names.Sort(StringComparer.Ordinal);
        }

        IReadOnlyList<string> IItemNames.Names => m_Names;

        IReadOnlyList<string> IItemNames.Kinds => m_Kinds;
    }
}
