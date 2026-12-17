using System;

namespace RPGFramework.Core.Databases
{
    /// <summary>One of the game's modules: the interface it is bound to, and the scene it runs in.</summary>
    public sealed class ModuleDefinition
    {
        /// <summary>The interface the module is bound to in its scene's container, such as <c>IFieldModule</c>.</summary>
        public Type ModuleType { get; }

        /// <summary>The name of the module's scene, which must be in the build's scene list.</summary>
        public string Scene { get; }

        public ModuleDefinition(Type moduleType, string scene)
        {
            ModuleType = moduleType;
            Scene      = scene;
        }
    }
}
