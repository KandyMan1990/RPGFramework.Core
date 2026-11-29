using System.Threading.Tasks;

namespace RPGFramework.Core.StreamingAssets
{
    /// <summary>Reads a file from StreamingAssets: from the file system, or by web request on Android and WebGL.</summary>
    internal interface IStreamingAssetLoader
    {
        /// <summary>The whole file, or null when there is none.</summary>
        Task<byte[]> LoadAsync(string location);
    }
}
