using System;
using System.Collections.Generic;
using System.IO;
using RPGFramework.DI;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// What a player build needs of module scenes, which Core would only find out as a module loads: each module's
    /// scene in the build, and each module's scene holding the game's scene installer, the module's own bindings and, for
    /// a module that needs one, its UI.
    /// </summary>
    internal static class ModuleScenesCheck
    {
        /// <summary>
        /// Adds a line to <paramref name="problems" /> for each scene one of <paramref name="modules" /> runs in that is
        /// not among <paramref name="builtScenes" />, which are paths, naming the first module asked for it.
        /// </summary>
        internal static void CheckBuild(DatabaseModule[] modules, string[] builtScenes, List<string> problems)
        {
            HashSet<string> reported = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < modules.Length; i++)
            {
                DatabaseModule module = modules[i];
                string         scene  = module.Definition.Scene;

                if (!IsBuilt(scene, builtScenes) && reported.Add(scene))
                {
                    problems.Add($"Module {module.Id} ({module.Definition.ModuleType?.Name}) runs in the scene [{scene}], which the build does not hold");
                }
            }
        }

        /// <summary>
        /// Adds a line to <paramref name="problems" /> for each part the scene named <paramref name="sceneName" /> lacks,
        /// given what its root objects hold, as <see cref="ModuleSceneContents" /> finds it for a load. A scene is a
        /// module's when it holds an <see cref="IModuleBindings" /> or one of <paramref name="modules" /> runs in it, and
        /// needs both that and an active scene installer with an installer assigned. A module whose component requires a
        /// <see cref="PanelRenderer" /> needs one that is on, with Panel Settings, too.
        /// </summary>
        internal static void CheckScene(string sceneName, IModuleBindings bindings, SceneInstallerMonoBehaviour installer, PanelRenderer ui, DatabaseModule[] modules, List<string> problems)
        {
            if (bindings == null && !IsNamed(sceneName, modules))
            {
                return;
            }

            if (bindings == null)
            {
                problems.Add($"{sceneName} is a module's scene but has no active component implementing {nameof(IModuleBindings)}");
            }

            if (installer == null)
            {
                problems.Add($"{sceneName} is a module's scene but has no active {nameof(SceneInstallerMonoBehaviour)}, which every module's scene needs, even with nothing to bind");
            }
            else if (installer.SceneInstaller == null)
            {
                problems.Add($"{sceneName}'s {nameof(SceneInstallerMonoBehaviour)} has no scene installer assigned");
            }

            string uiProblem = NeedsUI(bindings) ? ModuleSceneContents.UIProblem(sceneName, ui) : null;

            if (uiProblem != null)
            {
                problems.Add(uiProblem);
            }
        }

        // A module says it has a UI by its component requiring the renderer, which Unity then adds beside it.
        private static bool NeedsUI(IModuleBindings bindings)
        {
            if (bindings == null)
            {
                return false;
            }

            object[] attributes = bindings.GetType().GetCustomAttributes(typeof(RequireComponent), true);
            Type     renderer   = typeof(PanelRenderer);

            for (int i = 0; i < attributes.Length; i++)
            {
                RequireComponent required = (RequireComponent)attributes[i];

                if (required.m_Type0 == renderer || required.m_Type1 == renderer || required.m_Type2 == renderer)
                {
                    return true;
                }
            }

            return false;
        }

        // As Unity finds a scene to load: by its file's name, or by its path with or without the extension.
        private static bool IsBuilt(string scene, string[] builtScenes)
        {
            for (int i = 0; i < builtScenes.Length; i++)
            {
                string path = builtScenes[i];
                string name = Path.GetFileNameWithoutExtension(path);
                string bare = Path.ChangeExtension(path, null);

                if (Same(scene, path) || Same(scene, bare) || Same(scene, name))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsNamed(string sceneName, DatabaseModule[] modules)
        {
            for (int i = 0; i < modules.Length; i++)
            {
                string name = Path.GetFileNameWithoutExtension(modules[i].Definition.Scene);

                if (Same(sceneName, name))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool Same(string a, string b)
        {
            return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
        }
    }
}
