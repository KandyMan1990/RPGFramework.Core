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
        /// Asks where under <c>Assets</c> to save a new asset of this type, called <paramref name="title" /> to the
        /// author, and creates it there; false if the author cancels.
        /// </summary>
        bool Create(Type type, string title);
    }
}
