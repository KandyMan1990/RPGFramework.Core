using System;
using System.Collections.Generic;
using UnityEditor;

namespace RPGFramework.Core.Editor
{
    /// <summary>The codex's categories a picker can name, for a menu's entry listing one by its name's hash.</summary>
    public interface ICodexNames
    {
        /// <summary>Every category in the project's codex database, each once, sorted.</summary>
        IReadOnlyList<string> Categories { get; }
    }

    /// <summary><see cref="ICodexNames" /> read from the project's codex database as it is made.</summary>
    public sealed class CodexNames : ICodexNames
    {
        private readonly List<string> m_Categories;

        public CodexNames()
        {
            m_Categories = new List<string>();

            string[] paths = CodexExport.ProjectDatabasePaths();

            for (int i = 0; i < paths.Length; i++)
            {
                CodexDatabaseAsset                database   = AssetDatabase.LoadAssetAtPath<CodexDatabaseAsset>(paths[i]);
                IReadOnlyList<CodexCategoryEntry> categories = database.Categories;

                for (int j = 0; j < categories.Count; j++)
                {
                    string name = categories[j].Name;

                    if (!string.IsNullOrEmpty(name) && !m_Categories.Contains(name))
                    {
                        m_Categories.Add(name);
                    }
                }
            }

            m_Categories.Sort(StringComparer.Ordinal);
        }

        IReadOnlyList<string> ICodexNames.Categories => m_Categories;
    }
}
