using System;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Creates a project's game data asset where the Game Data window's Create puts one, for a section that shows more
    /// than the asset's inspector, as the Fields tab does.
    /// </summary>
    public interface IProjectAssetFactory
    {
        /// <summary>
        /// Creates an asset of the type in <c>Assets/RPG Framework</c>, or its <c>Editor</c> folder where the type's
        /// assembly is an editor one, named as its create menu names it, or by <paramref name="title" /> where it has
        /// none.
        /// </summary>
        /// <param name="assetType">The asset's type, internal or not.</param>
        /// <param name="title">What the author calls it, such as Field Designer Data.</param>
        void Create(Type assetType, string title);
    }
}
