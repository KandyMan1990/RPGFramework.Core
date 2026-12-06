using System.Threading.Tasks;
using RPGFramework.Core.StreamingAssets;
#if UNITY_EDITOR
using System.IO;
#endif

namespace RPGFramework.Core.Databases
{
    /// <summary>Reads the equipment file afresh for every caller, keeping nothing.</summary>
    internal sealed class EquipmentDatabaseLoader : IEquipmentDatabaseLoader
    {
        private readonly IStreamingAssetLoader m_StreamingAssets;
        private readonly string                m_Location;

        internal EquipmentDatabaseLoader(IStreamingAssetLoader streamingAssets, string location)
        {
            m_StreamingAssets = streamingAssets;
            m_Location        = location;
        }

        async Task<IEquipmentDatabase> IEquipmentDatabaseLoader.LoadAsync()
        {
            byte[] file = await m_StreamingAssets.LoadAsync(m_Location);

#if UNITY_EDITOR
            if (file == null)
            {
                throw new FileNotFoundException($"No equipment file at {m_Location}. Export the equipment from the Equipment Database's inspector");
            }
#endif

            return EquipmentFile.Read(file);
        }
    }
}
