using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Finishes the UI of a module's object as a create menu makes it: Unity adds the Panel Renderer the module's component
    /// requires with no Panel Settings, and the build refuses a module's scene holding such a one.
    /// </summary>
    public interface IModuleUIBuilder
    {
        /// <summary>Gives the module's Panel Renderer Core's Panel Settings, and the layout the module shows in it.</summary>
        /// <param name="module">The object holding the module's component, and so its Panel Renderer.</param>
        /// <param name="layoutPath">The layout's asset path, or null for a module that adds its UI as it runs.</param>
        void Build(GameObject module, string layoutPath);
    }
}
