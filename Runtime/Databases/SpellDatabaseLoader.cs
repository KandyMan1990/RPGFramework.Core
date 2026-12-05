using System.Threading.Tasks;
using RPGFramework.Core.StreamingAssets;
#if UNITY_EDITOR
using System.IO;
#endif

namespace RPGFramework.Core.Databases
{
    /// <summary>Reads the spell file afresh for every caller, keeping nothing.</summary>
    internal sealed class SpellDatabaseLoader : ISpellDatabaseLoader
    {
        private readonly IStreamingAssetLoader m_StreamingAssets;
        private readonly string                m_Location;

        internal SpellDatabaseLoader(IStreamingAssetLoader streamingAssets, string location)
        {
            m_StreamingAssets = streamingAssets;
            m_Location        = location;
        }

        async Task<ISpellDatabase> ISpellDatabaseLoader.LoadAsync()
        {
            byte[] file = await m_StreamingAssets.LoadAsync(m_Location);

#if UNITY_EDITOR
            if (file == null)
            {
                throw new FileNotFoundException($"No spell file at {m_Location}. Export the spells from the Spell Database's inspector");
            }
#endif

            return SpellFile.Read(file);
        }
    }
}
