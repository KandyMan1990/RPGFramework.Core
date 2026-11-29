using System.Threading.Tasks;
using RPGFramework.Core.StreamingAssets;
#if UNITY_EDITOR
using System.IO;
#endif

namespace RPGFramework.Core.Databases
{
    /// <summary>Reads the item file afresh for every caller, keeping nothing.</summary>
    internal sealed class ItemDatabaseLoader : IItemDatabaseLoader
    {
        private readonly IStreamingAssetLoader m_StreamingAssets;
        private readonly string                m_Location;

        internal ItemDatabaseLoader(IStreamingAssetLoader streamingAssets, string location)
        {
            m_StreamingAssets = streamingAssets;
            m_Location        = location;
        }

        async Task<IItemDatabase> IItemDatabaseLoader.LoadAsync()
        {
            byte[] file = await m_StreamingAssets.LoadAsync(m_Location);

#if UNITY_EDITOR
            if (file == null)
            {
                throw new FileNotFoundException($"No item file at {m_Location}. Export the items from the Item Database's inspector");
            }
#endif

            return ItemFile.Read(file);
        }
    }
}
