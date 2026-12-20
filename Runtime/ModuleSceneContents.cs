using RPGFramework.DI;
using UnityEngine;

namespace RPGFramework.Core
{
    /// <summary>
    /// What a module's scene must hold, found among its root objects as a load finds it: the game's scene installer and
    /// the module's own bindings, each active. The build's scene check asks the same, so the two cannot disagree.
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
