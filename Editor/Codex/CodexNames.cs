using System;
using System.Collections.Generic;
using RPGFramework.Core.Memory;
using UnityEditor;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The codex's categories and entries a picker can name, for a menu's entry listing a category by its name's hash, and
    /// where each entry keeps its state, for a script setting one.
    /// </summary>
    public interface ICodexNames
    {
        /// <summary>Every category in the project's codex database, each once, sorted.</summary>
        IReadOnlyList<string> Categories { get; }

        /// <summary>Every entry in the project's codex database, each once, sorted.</summary>
        IReadOnlyList<string> Entries { get; }

        /// <summary>
        /// Where an entry keeps its state: its element of its category's array, as a variable's path, <c>CodexBestiary[3]</c>.
        /// False for an entry the codex lacks, or one in no category it declares.
        /// </summary>
        bool TryGetPlace(string entry, out string place);
    }

    /// <summary><see cref="ICodexNames" /> read from the project's codex database as it is made.</summary>
    public sealed class CodexNames : ICodexNames
    {
        private readonly List<string>               m_Categories;
        private readonly List<string>               m_Entries;
        private readonly Dictionary<string, string> m_Places;

        public CodexNames()
        {
            m_Categories = new List<string>();
            m_Entries    = new List<string>();
            m_Places     = new Dictionary<string, string>(StringComparer.Ordinal);

            string[] paths = CodexExport.ProjectDatabasePaths();

            for (int i = 0; i < paths.Length; i++)
            {
                Read(AssetDatabase.LoadAssetAtPath<CodexDatabaseAsset>(paths[i]));
            }

            m_Categories.Sort(StringComparer.Ordinal);
            m_Entries.Sort(StringComparer.Ordinal);
        }

        IReadOnlyList<string> ICodexNames.Categories => m_Categories;

        IReadOnlyList<string> ICodexNames.Entries => m_Entries;

        bool ICodexNames.TryGetPlace(string entry, out string place) => m_Places.TryGetValue(entry, out place);

        private void Read(CodexDatabaseAsset database)
        {
            IReadOnlyList<CodexCategoryEntry> categories = database.Categories;
            IReadOnlyList<CodexEntry>         entries    = database.Entries;

            for (int i = 0; i < categories.Count; i++)
            {
                string name = categories[i].Name;

                if (!string.IsNullOrEmpty(name) && !m_Categories.Contains(name))
                {
                    m_Categories.Add(name);
                }
            }

            for (int i = 0; i < entries.Count; i++)
            {
                CodexEntry entry = entries[i];

                if (string.IsNullOrEmpty(entry.Name) || m_Entries.Contains(entry.Name))
                {
                    continue;
                }

                m_Entries.Add(entry.Name);

                string array = ArrayOf(categories, entry.Category);

                if (!string.IsNullOrEmpty(array) && entry.Element >= 0)
                {
                    m_Places.Add(entry.Name, VariablePath.Element(array, entry.Element));
                }
            }
        }

        private static string ArrayOf(IReadOnlyList<CodexCategoryEntry> categories, string category)
        {
            for (int i = 0; i < categories.Count; i++)
            {
                if (!string.IsNullOrEmpty(category) && categories[i].Name == category)
                {
                    return categories[i].Array;
                }
            }

            return null;
        }
    }
}
