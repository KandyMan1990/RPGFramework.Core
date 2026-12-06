using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Refuses to build a player whose item, spell or equipment file does not hold the project's database as it is now —
    /// an entry changed, an icon edited, or never exported — as a player reads them from those files alone. A project
    /// with no such database needs no file.
    /// </summary>
    internal sealed class DatabaseFileBuildCheck : IPreprocessBuildWithReport
    {
        int IOrderedCallback.callbackOrder => 0;

        void IPreprocessBuildWithReport.OnPreprocessBuild(BuildReport report)
        {
            Check<ItemDatabaseAsset>(ItemExport.TITLE, ItemExport.FILE_PATH, ItemExport.Problems, ItemExport.IsExported);
            Check<SpellDatabaseAsset>(SpellExport.TITLE, SpellExport.FILE_PATH, SpellExport.Problems, SpellExport.IsExported);
            Check<EquipmentDatabaseAsset>(EquipmentExport.TITLE, EquipmentExport.FILE_PATH, EquipmentExport.ProjectProblems, EquipmentExport.IsExported);
        }

        private static void Check<T>(string title, string filePath, Func<T, string[]> findProblems, Func<T, bool> isExported) where T : ScriptableObject
        {
            string[] paths = DatabaseExport.ProjectDatabasePaths<T>();

            if (paths.Length == 0)
            {
                return;
            }

            if (paths.Length > 1)
            {
                throw new BuildFailedException($"{paths.Length} {title}s in the project ({string.Join(", ", paths)}), where a game has one, which its export writes to {filePath}");
            }

            T        database = AssetDatabase.LoadAssetAtPath<T>(paths[0]);
            string[] problems = findProblems(database);

            if (problems.Length > 0)
            {
                throw new BuildFailedException($"The {title} {paths[0]} has {problems.Length} problem(s):\n  {string.Join("\n  ", problems)}");
            }

            if (!File.Exists(filePath))
            {
                throw new BuildFailedException($"The {title} has never been exported, and a player reads it from {filePath}. Export it from its inspector");
            }

            if (!isExported(database))
            {
                throw new BuildFailedException($"The {title}, or something it names, has changed since it was last exported, and a player reads it from {filePath}. Export it again from its inspector");
            }
        }
    }
}
