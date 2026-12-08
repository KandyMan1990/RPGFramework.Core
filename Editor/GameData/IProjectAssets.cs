using System;
using Object = UnityEngine.Object;

namespace RPGFramework.Core.Editor
{
    /// <summary>The project's assets of a type, as the Game Data window finds, loads and creates them.</summary>
    internal interface IProjectAssets
    {
        /// <summary>The paths of the assets of exactly this type under <c>Assets</c>, in path order.</summary>
        string[] PathsOf(Type type);

        /// <summary>The asset of this type at a path.</summary>
        Object Load(string path, Type type);

        /// <summary>
        /// Creates a new asset of this type in <c>Assets/RPG Framework</c>, or its <c>Editor</c> folder where the type's
        /// assembly is an editor one, named as its create menu names it, or <paramref name="title" /> where it has none.
        /// </summary>
        void Create(Type type, string title);
    }
}
