namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Makes a new asset for a list of assets drawn through <see cref="IDatabaseInspectorFactory.CreateForAssets" />:
    /// a transition, an arena's prefab, a song.
    /// </summary>
    public interface IListedAssetFactory
    {
        /// <summary>What Add offers to make, by name, one each; with one, Add makes it at once.</summary>
        string[] Kinds { get; }

        /// <summary>The folder a new asset goes in where the list has no asset to put it beside, under <c>Assets</c>.</summary>
        string Folder { get; }

        /// <summary>The file extension of an asset of the kind, with its dot: <c>.asset</c>, <c>.prefab</c>.</summary>
        /// <param name="kind">Its place in <see cref="Kinds" />.</param>
        string Extension(int kind);

        /// <summary>What a new asset of the kind is named, a number added while it is taken.</summary>
        /// <param name="kind">Its place in <see cref="Kinds" />.</param>
        string NewName(int kind);

        /// <summary>Makes an asset of the kind at a path no asset has.</summary>
        /// <param name="kind">Its place in <see cref="Kinds" />.</param>
        /// <param name="path">Where, from <c>Assets</c>, its extension included.</param>
        UnityEngine.Object Create(int kind, string path);
    }
}
