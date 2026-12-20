using System.Collections.Generic;
using RPGFramework.DI;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Refuses a player build holding a module's scene without the module's bindings or the game's scene installer,
    /// which a player would find missing only as the module loads. In play mode it does nothing: Core's own check throws
    /// as such a scene loads.
    /// </summary>
    internal sealed class ModuleSceneBuildCheck : IProcessSceneWithReport
    {
        int IOrderedCallback.callbackOrder => 0;

        void IProcessSceneWithReport.OnProcessScene(Scene scene, BuildReport report)
        {
            if (report == null)
            {
                return;
            }

            DatabaseModule[]            modules   = ModuleDatabaseScenes.FindInProject(new List<string>());
            GameObject[]                roots     = scene.GetRootGameObjects();
            IModuleBindings             bindings  = ModuleSceneContents.FindBindings(roots);
            SceneInstallerMonoBehaviour installer = ModuleSceneContents.FindInstaller(roots);
            List<string>                problems  = new List<string>();

            ModuleScenesCheck.CheckScene(scene.name, bindings, installer, modules, problems);

            if (problems.Count > 0)
            {
                throw new BuildFailedException($"{scene.name} cannot be loaded as a module ({problems.Count}):\n  {string.Join("\n  ", problems)}");
            }
        }
    }
}
