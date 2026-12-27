using System.Collections.Generic;
using RPGFramework.Core.Memory;
using UnityEditor;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The codex's categories keeping their entries' states, and what has been read of them, in an array each, and its paragraphs shown only while a variable
    /// holds, for the Variable Map's Delete to list.
    /// </summary>
    internal sealed class CodexVariableReaders : IVariableReaders
    {
        private readonly CodexDatabaseAsset[] m_Databases;

        /// <summary>The project's codex databases, read as Delete asks.</summary>
        public CodexVariableReaders()
        {
            m_Databases = null;
        }

        internal CodexVariableReaders(CodexDatabaseAsset[] databases)
        {
            m_Databases = databases;
        }

        string[] IVariableReaders.ReadersOf(VariableMapAsset map, string variableName, uint variableId)
        {
            CodexDatabaseAsset[] databases = m_Databases ?? ProjectDatabases();
            List<string>         readers   = new List<string>();

            for (int i = 0; i < databases.Length; i++)
            {
                IReadOnlyList<CodexCategoryEntry> categories = databases[i].Categories;

                for (int j = 0; j < categories.Count; j++)
                {
                    if (categories[j].Array == variableName)
                    {
                        readers.Add($"the codex's category {categories[j].Name}");
                    }

                    if (categories[j].ReadIn == variableName)
                    {
                        readers.Add($"the codex's category {categories[j].Name}, for what has been read");
                    }
                }

                AddParagraphs(databases[i].Entries, variableName, readers);
            }

            return readers.ToArray();
        }

        private static void AddParagraphs(IReadOnlyList<CodexEntry> entries, string variableName, List<string> readers)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                IReadOnlyList<CodexParagraphEntry> paragraphs = entries[i].Paragraphs;

                for (int j = 0; j < paragraphs.Count; j++)
                {
                    if (DatabaseExport.Holds(paragraphs[j].ShownWhen, variableName))
                    {
                        readers.Add($"the codex's {entries[i].Name}, in paragraph {j + 1}");
                    }
                }
            }
        }

        private static CodexDatabaseAsset[] ProjectDatabases()
        {
            string[]             paths     = CodexExport.ProjectDatabasePaths();
            CodexDatabaseAsset[] databases = new CodexDatabaseAsset[paths.Length];

            for (int i = 0; i < paths.Length; i++)
            {
                databases[i] = AssetDatabase.LoadAssetAtPath<CodexDatabaseAsset>(paths[i]);
            }

            return databases;
        }
    }
}
