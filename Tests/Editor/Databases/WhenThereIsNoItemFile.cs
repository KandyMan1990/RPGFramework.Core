using System.IO;
using NUnit.Framework;
using RPGFramework.Core.Databases;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>The loader asked for a file StreamingAssets does not hold, in the editor.</summary>
    internal sealed class WhenThereIsNoItemFile
    {
        private IItemDatabaseLoader m_Loader;

        [SetUp]
        public void SetUp()
        {
            m_Loader = new ItemDatabaseLoader(new FakeStreamingAssetLoader(null), "StreamingAssets/Items.bin");
        }

        [Test]
        public void ThenLoadingSaysToExportTheItems()
        {
            FileNotFoundException thrown = Assert.Throws<FileNotFoundException>(() => m_Loader.LoadAsync().GetAwaiter().GetResult());

            Assert.That(thrown.Message, Does.Contain("Export the items"));
        }
    }
}
