using System;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The project's one database of a type, exported to the file a player reads. A project with none has nothing to
    /// export, or an empty file where the game reads one whatever it has; one with several cannot say which to write.
    /// </summary>
    internal sealed class DatabaseFileExport<T> : IDatabaseFileExport where T : ScriptableObject
    {
        private readonly string            m_Title;
        private readonly string            m_FilePath;
        private readonly Func<T, string[]> m_FindProblems;
        private readonly Func<T, bool>     m_IsExported;
        private readonly Func<T, bool>     m_Export;
        private readonly Func<bool>        m_IsEmptyExported;
        private readonly Func<bool>        m_ExportEmpty;

        internal DatabaseFileExport(string title, string filePath, Func<T, string[]> findProblems, Func<T, bool> isExported, Func<T, bool> export)
            : this(title, filePath, findProblems, isExported, export, null, null)
        {
        }

        /// <param name="title">What the database is called in a problem.</param>
        /// <param name="filePath">The file its export writes.</param>
        /// <param name="findProblems">What stops a database being exported.</param>
        /// <param name="isExported">Whether the file holds a database as it is now.</param>
        /// <param name="export">Writes a database's file, where it would change.</param>
        /// <param name="isEmptyExported">Whether the file is the empty one a project with no database has; null where it has no file.</param>
        /// <param name="exportEmpty">Writes the empty file, where it would change; null where a project with no database has no file.</param>
        internal DatabaseFileExport(string title, string filePath, Func<T, string[]> findProblems, Func<T, bool> isExported, Func<T, bool> export,
                                    Func<bool> isEmptyExported, Func<bool> exportEmpty)
        {
            m_Title           = title;
            m_FilePath        = filePath;
            m_FindProblems    = findProblems;
            m_IsExported      = isExported;
            m_Export          = export;
            m_IsEmptyExported = isEmptyExported;
            m_ExportEmpty     = exportEmpty;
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
                    return m_IsEmptyExported == null || m_IsEmptyExported();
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
            else if (paths.Length == 0)
            {
                m_ExportEmpty?.Invoke();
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
