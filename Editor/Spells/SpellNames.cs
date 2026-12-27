using System;
using System.Collections.Generic;
using UnityEditor;

namespace RPGFramework.Core.Editor
{
    /// <summary>The spells a picker can name, for anything that stores a spell's name hash.</summary>
    public interface ISpellNames
    {
        /// <summary>Every spell in the project's spell database, each once, sorted.</summary>
        IReadOnlyList<string> Names { get; }

        /// <summary>
        /// Whether any spell has something for the Magic menu to say once it is cast, or where it would change nothing.
        /// </summary>
        bool HasNotices { get; }
    }

    /// <summary><see cref="ISpellNames" /> read from the project's spell database as it is made.</summary>
    public sealed class SpellNames : ISpellNames
    {
        private readonly List<string> m_Names;
        private readonly bool         m_HasNotices;

        public SpellNames()
        {
            m_Names = new List<string>();

            string[] paths = SpellExport.ProjectDatabasePaths();

            for (int i = 0; i < paths.Length; i++)
            {
                SpellDatabaseAsset database = AssetDatabase.LoadAssetAtPath<SpellDatabaseAsset>(paths[i]);

                if (database == null)
                {
                    continue;
                }

                IReadOnlyList<SpellEntry> spells = database.Spells;

                for (int j = 0; j < spells.Count; j++)
                {
                    string name = spells[j].Name;

                    m_HasNotices |= DatabaseExport.HasNotices(spells[j]);

                    if (!string.IsNullOrEmpty(name) && !m_Names.Contains(name))
                    {
                        m_Names.Add(name);
                    }
                }
            }

            m_Names.Sort(StringComparer.Ordinal);
        }

        IReadOnlyList<string> ISpellNames.Names => m_Names;

        bool ISpellNames.HasNotices => m_HasNotices;
    }
}
