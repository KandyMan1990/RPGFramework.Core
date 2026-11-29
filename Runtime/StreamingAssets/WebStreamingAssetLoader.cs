using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace RPGFramework.Core.StreamingAssets
{
    /// <summary>
    /// StreamingAssets on Android, inside the APK behind a <c>jar:file://</c> URL, and on WebGL, beside the page: both
    /// reached only by web request.
    /// </summary>
    internal sealed class WebStreamingAssetLoader : IStreamingAssetLoader
    {
        private const long HTTP_NOT_FOUND = 404L;

        async Task<byte[]> IStreamingAssetLoader.LoadAsync(string location)
        {
            using UnityWebRequest request = UnityWebRequest.Get(location);

            await request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                return request.downloadHandler.data;
            }

            bool notFound = request.result == UnityWebRequest.Result.ProtocolError   && request.responseCode == HTTP_NOT_FOUND ||
                            request.result == UnityWebRequest.Result.ConnectionError && request.responseCode == 0L && IsLocal(location);

            if (notFound)
            {
                return null;
            }

            throw new IOException($"{nameof(WebStreamingAssetLoader)}: status [{request.result}], code [{request.responseCode}], error [{request.error}] requesting {location}");
        }

        private static bool IsLocal(string location)
        {
            return location.StartsWith("file://") || location.StartsWith("jar:file://");
        }
    }
}
