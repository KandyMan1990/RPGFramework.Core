using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace RPGFramework.Core
{
    internal sealed class ModuleScene : IModuleScene
    {
        private readonly Scene m_Scene;

        internal ModuleScene(Scene scene)
        {
            m_Scene = scene;
        }

        T IModuleScene.Find<T>()
        {
            // A copy: Scene is a mutable struct, so a readonly field's would be copied anyway, out of sight.
            Scene        scene = m_Scene;
            GameObject[] roots = scene.GetRootGameObjects();

            for (int i = 0; i < roots.Length; i++)
            {
                T found = roots[i].GetComponentInChildren<T>();

                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }

        // Unity gives the root from inside its walk of the panels, where making or destroying one throws, so whoever
        // waits for it goes on after that.
        Task<VisualElement> IModuleScene.FindUIRootAsync()
        {
            Scene                               scene = m_Scene;
            PanelRenderer                       ui    = ModuleSceneContents.FindUI(scene.GetRootGameObjects());
            TaskCompletionSource<VisualElement> found = new TaskCompletionSource<VisualElement>(TaskCreationOptions.RunContinuationsAsynchronously);

#if UNITY_EDITOR
            string problem = ModuleSceneContents.UIProblem(scene.name, ui);

            if (problem != null)
            {
                Debug.LogError(problem);
            }
#endif

            ui.RegisterUIReloadCallback((_, root, _) => found.TrySetResult(root));

            return found.Task;
        }
    }
}
