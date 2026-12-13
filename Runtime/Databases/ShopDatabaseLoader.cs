using System.Threading.Tasks;
using RPGFramework.Core.StreamingAssets;
#if UNITY_EDITOR
using System.IO;
#endif

namespace RPGFramework.Core.Databases
{
    /// <summary>Reads the shop file afresh for every caller, keeping nothing.</summary>
    internal sealed class ShopDatabaseLoader : IShopDatabaseLoader
    {
        private readonly IStreamingAssetLoader m_StreamingAssets;
        private readonly string                m_Location;

        internal ShopDatabaseLoader(IStreamingAssetLoader streamingAssets, string location)
        {
            m_StreamingAssets = streamingAssets;
            m_Location        = location;
        }

        async Task<IShopDatabase> IShopDatabaseLoader.LoadAsync()
        {
            byte[] file = await m_StreamingAssets.LoadAsync(m_Location);

#if UNITY_EDITOR
            if (file == null)
            {
                throw new FileNotFoundException($"No shop file at {m_Location}. Export the shops from the Shop Database's inspector");
            }
#endif

            return ShopFile.Read(file);
        }
    }
}
