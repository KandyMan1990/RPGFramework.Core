using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Refuses to build a player whose item file does not hold the project's item database as it is now — an item or a
    /// kind changed, an icon edited, or never exported — as a player reads its items from that file alone.
    /// </summary>
    internal sealed class ItemFileBuildCheck : IPreprocessBuildWithReport
    {
        int IOrderedCallback.callbackOrder => 0;

        void IPreprocessBuildWithReport.OnPreprocessBuild(BuildReport report)
        {
            string[] paths = ItemExport.ProjectDatabasePaths();

            if (paths.Length == 0)
            {
                return;
            }

            if (paths.Length > 1)
            {
                throw new BuildFailedException($"{paths.Length} item databases in the project ({string.Join(", ", paths)}), where a game has one, which its export writes to {ItemExport.FILE_PATH}");
            }

            ItemDatabaseAsset database = AssetDatabase.LoadAssetAtPath<ItemDatabaseAsset>(paths[0]);
            string[]          problems = ItemExport.Problems(database);

            if (problems.Length > 0)
            {
                throw new BuildFailedException($"The item database {paths[0]} has {problems.Length} problem(s):\n  {string.Join("\n  ", problems)}");
            }

            if (!File.Exists(ItemExport.FILE_PATH))
            {
                throw new BuildFailedException($"The items have never been exported, and a player reads them from {ItemExport.FILE_PATH}. Export them from the Item Database's inspector");
            }

            if (!ItemExport.IsExported(database))
            {
                throw new BuildFailedException($"The items or their icons have changed since they were last exported, and a player reads them from {ItemExport.FILE_PATH}. Export them again from the Item Database's inspector");
            }
        }
    }
}
