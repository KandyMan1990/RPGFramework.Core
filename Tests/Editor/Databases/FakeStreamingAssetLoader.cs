using System.Threading.Tasks;
using RPGFramework.Core.StreamingAssets;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>One file held in memory, or none, and the location last asked for.</summary>
    internal sealed class FakeStreamingAssetLoader : IStreamingAssetLoader
    {
        private readonly byte[] m_File;

        internal FakeStreamingAssetLoader(byte[] file)
        {
            m_File = file;
        }

        internal string Asked { get; private set; }

        Task<byte[]> IStreamingAssetLoader.LoadAsync(string location)
        {
            Asked = location;

            return Task.FromResult(m_File);
        }
    }
}
