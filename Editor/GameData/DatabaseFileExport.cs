using System;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The project's one database of a type, exported to the file a player reads. A project with none has nothing to
    /// export; one with several cannot say which to write.
    /// </summary>
    internal sealed class DatabaseFileExport<T> : IDatabaseFileExport where T : ScriptableObject
    {
        private readonly string           m_Title;
        private readonly string           m_FilePath;
        private readonly Func<T, string[]> m_FindProblems;
        private readonly Func<T, bool>     m_IsExported;
        private readonly Func<T, bool>     m_Export;

        internal DatabaseFileExport(string title, string filePath, Func<T, string[]> findProblems, Func<T, bool> isExported, Func<T, bool> export)
        {
            m_Title        = title;
            m_FilePath     = filePath;
            m_FindProblems = findProblems;
            m_IsExported   = isExported;
            m_Export       = export;
        }

        string[] IDatabaseFileExport.Problems => FindProblems();

        private string[] FindProblems()
        {
            string[] paths = DatabaseExport.ProjectDatabasePaths<T>();

            if (paths.Length == 0)
            {
                return Array.Empty<string>();
            }

            if (paths.Length > 1)
            {
                return new[] { $"{paths.Length} {m_Title}s in the project ({string.Join(", ", paths)}), where a game has one, which its export writes to {m_FilePath}" };
            }

            return m_FindProblems(AssetDatabase.LoadAssetAtPath<T>(paths[0]));
        }

        bool IDatabaseFileExport.IsExported
        {
            get
            {
                string[] paths = DatabaseExport.ProjectDatabasePaths<T>();

                if (paths.Length == 0)
                {
                    return true;
                }

                return paths.Length == 1 && m_IsExported(AssetDatabase.LoadAssetAtPath<T>(paths[0]));
            }
        }

        void IDatabaseFileExport.Export()
        {
            Export();
        }

        private void Export()
        {
            string[] paths = DatabaseExport.ProjectDatabasePaths<T>();

            if (paths.Length == 1)
            {
                m_Export(AssetDatabase.LoadAssetAtPath<T>(paths[0]));
            }
        }

        string[] IDatabaseFileExport.BuildForPlayer()
        {
            string[] problems = FindProblems();

            if (problems.Length > 0)
            {
                return problems;
            }

            Export();

            return Array.Empty<string>();
        }
    }
}
