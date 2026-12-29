namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// A folder Unity builds asset bundles into, kept between builds so that Unity builds again only the bundles whose
    /// assets changed, and tidied after each.
    /// </summary>
    public interface IAssetBundleFolder
    {
        /// <summary>
        /// Deletes every bundle in the folder not named, with its manifest and the <c>.meta</c> files beside them,
        /// keeping the folder's own manifest. Unity writes a bundle's name in lower case, and so it is compared. In each
        /// manifest kept, a bundle it uses is left with its file's name alone: Unity writes its full path, and a player
        /// ships the manifest, so whoever has the game could read whose machine built it.
        /// </summary>
        /// <returns>Whether it changed anything.</returns>
        bool Tidy(string folder, string[] bundleNames);
    }
}
