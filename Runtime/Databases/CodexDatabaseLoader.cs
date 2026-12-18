using System.Threading.Tasks;
using RPGFramework.Core.StreamingAssets;
#if UNITY_EDITOR
using System.IO;
#endif

namespace RPGFramework.Core.Databases
{
    /// <summary>Reads the codex file afresh for every caller, keeping nothing.</summary>
    internal sealed class CodexDatabaseLoader : ICodexDatabaseLoader
    {
        private readonly IStreamingAssetLoader m_StreamingAssets;
        private readonly string                m_Location;

        internal CodexDatabaseLoader(IStreamingAssetLoader streamingAssets, string location)
        {
            m_StreamingAssets = streamingAssets;
            m_Location        = location;
        }

        async Task<ICodexDatabase> ICodexDatabaseLoader.LoadAsync()
        {
            byte[] file = await m_StreamingAssets.LoadAsync(m_Location);

#if UNITY_EDITOR
            if (file == null)
            {
                throw new FileNotFoundException($"No codex file at {m_Location}. Export the codex from the Codex Database's inspector");
            }
#endif

            return CodexFile.Read(file);
        }
    }
}
