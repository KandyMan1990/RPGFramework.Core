using System.Threading.Tasks;

namespace RPGFramework.Core.StreamingAssets
{
    /// <summary>
    /// Reads a file from StreamingAssets: from the file system, or by web request on Android and WebGL. Bound by Core, for a
    /// module's file or a game's own.
    /// </summary>
    public interface IStreamingAssetLoader
    {
        /// <summary>The whole file, or null when there is none.</summary>
        /// <param name="location">The file's place under <c>Application.streamingAssetsPath</c>, that path included.</param>
        Task<byte[]> LoadAsync(string location);
    }
}
