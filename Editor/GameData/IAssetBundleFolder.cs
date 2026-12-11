namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// A folder Unity builds asset bundles into, kept between builds so that Unity builds again only the bundles whose
    /// assets changed, and cleared of what is no longer listed.
    /// </summary>
    public interface IAssetBundleFolder
    {
        /// <summary>
        /// Deletes every bundle in the folder not named, with its manifest and the <c>.meta</c> files beside them,
        /// keeping the folder's own manifest. Unity writes a bundle's name in lower case, and so it is compared.
        /// </summary>
        /// <returns>Whether it deleted anything.</returns>
        bool DeleteAllBut(string folder, string[] bundleNames);
    }
}
