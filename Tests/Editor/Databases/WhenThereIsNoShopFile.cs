using System.IO;
using NUnit.Framework;
using RPGFramework.Core.Databases;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>The loader asked for a file StreamingAssets does not hold, in the editor.</summary>
    internal sealed class WhenThereIsNoShopFile
    {
        private IShopDatabaseLoader m_Loader;

        [SetUp]
        public void SetUp()
        {
            m_Loader = new ShopDatabaseLoader(new FakeStreamingAssetLoader(null), "StreamingAssets/Shops.bin");
        }

        [Test]
        public void ThenLoadingSaysToExportTheShops()
        {
            FileNotFoundException thrown = Assert.Throws<FileNotFoundException>(() => m_Loader.LoadAsync().GetAwaiter().GetResult());

            Assert.That(thrown.Message, Does.Contain("Export the shops"));
        }
    }
}
