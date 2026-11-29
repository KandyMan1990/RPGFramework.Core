using System.IO;
using System.Threading.Tasks;

namespace RPGFramework.Core.StreamingAssets
{
    /// <summary>StreamingAssets on a platform that keeps them as files.</summary>
    internal sealed class FileStreamingAssetLoader : IStreamingAssetLoader
    {
        async Task<byte[]> IStreamingAssetLoader.LoadAsync(string location)
        {
            if (!File.Exists(location))
            {
                return null;
            }

            return await File.ReadAllBytesAsync(location);
        }
    }
}
