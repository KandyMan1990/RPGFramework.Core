using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Refuses a player build that leaves out a scene a module runs in. The scene list is the build's own, as a build
    /// profile's may differ from the one the editor plays, and a player would fail on Unity's error, then a null load.
    /// </summary>
    internal sealed class ModuleScenesBuild : BuildPlayerProcessor
    {
        public override void PrepareForBuild(BuildPlayerContext buildPlayerContext)
        {
            List<string>     unasked  = new List<string>();
            DatabaseModule[] modules  = ModuleDatabaseScenes.FindInProject(unasked);
            string[]         scenes   = buildPlayerContext.BuildPlayerOptions.scenes ?? EditorBuildSettingsScene.GetActiveSceneList(EditorBuildSettings.scenes);
            List<string>     problems = new List<string>();

            for (int i = 0; i < unasked.Count; i++)
            {
                Debug.LogWarning(unasked[i]);
            }

            ModuleScenesCheck.CheckBuild(modules, scenes, problems);

            if (problems.Count > 0)
            {
                throw new BuildFailedException($"{problems.Count} module(s) run in a scene the build does not hold:\n  {string.Join("\n  ", problems)}");
            }
        }
    }
}
