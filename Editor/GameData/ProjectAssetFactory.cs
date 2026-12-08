using System;

namespace RPGFramework.Core.Editor
{
    /// <summary>Creates a project's game data asset where the Game Data window puts one, for another package's section.</summary>
    public sealed class ProjectAssetFactory : IProjectAssetFactory
    {
        void IProjectAssetFactory.Create(Type assetType, string title) => ProjectAssets.CreateNew(assetType, title);
    }
}
