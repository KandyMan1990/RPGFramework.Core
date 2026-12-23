using RPGFramework.DI;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core
{
    /// <summary>
    /// What a module's scene must hold, found among its root objects as a load finds it: the game's scene installer, the
    /// module's own bindings and, for a module with a UI, its Panel Renderer, each active. The build's scene check asks
    /// the same, so the two cannot disagree.
    /// </summary>
    internal static class ModuleSceneContents
    {
        internal static SceneInstallerMonoBehaviour FindInstaller(GameObject[] roots)
        {
            return Find<SceneInstallerMonoBehaviour>(roots);
        }

        internal static IModuleBindings FindBindings(GameObject[] roots)
        {
            return Find<IModuleBindings>(roots);
        }

        internal static PanelRenderer FindUI(GameObject[] roots)
        {
            return Find<PanelRenderer>(roots);
        }

#if UNITY_EDITOR
        /// <summary>
        /// What is wrong with the scene named <paramref name="sceneName" /> for a module with a UI, given the renderer
        /// <see cref="FindUI" /> found in it, or null: Unity builds no UI without one that is on and has Panel Settings.
        /// </summary>
        internal static string UIProblem(string sceneName, PanelRenderer ui)
        {
            if (ui == null)
            {
                return $"{sceneName} has no active {nameof(PanelRenderer)}, which its module needs for its UI";
            }

            if (!ui.enabled)
            {
                return $"{sceneName}'s {nameof(PanelRenderer)} is switched off, and its module needs it for its UI";
            }

            return ui.panelSettings == null ? $"{sceneName}'s {nameof(PanelRenderer)} has no Panel Settings, without which its module has no UI" : null;
        }
#endif

        private static T Find<T>(GameObject[] roots) where T : class
        {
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
    }
}
