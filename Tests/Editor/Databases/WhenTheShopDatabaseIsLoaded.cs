using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>The usual shop database exported, and loaded through the loader from a file held in memory.</summary>
    internal sealed class WhenTheShopDatabaseIsLoaded
    {
        private const string LOCATION = "StreamingAssets/Shops.bin";

        private ShopDatabaseAsset        m_Asset;
        private FakeStreamingAssetLoader m_StreamingAssets;
        private IShopDatabase            m_Database;

        [SetUp]
        public void SetUp()
        {
            m_Asset = ShopAuthoring.Usual();

            byte[] file = ShopExport.Write(m_Asset);

            m_StreamingAssets = new FakeStreamingAssetLoader(file);

            IShopDatabaseLoader loader = new ShopDatabaseLoader(m_StreamingAssets, LOCATION);

            m_Database = loader.LoadAsync().GetAwaiter().GetResult();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenItIsReadFromTheShopFile()
        {
            Assert.That(m_StreamingAssets.Asked, Is.EqualTo(LOCATION));
        }

        [Test]
        public void ThenItHoldsTheShops()
        {
            bool found = m_Database.TryGetDefinition(Fnv1a64.Hash(ShopAuthoring.ARMOURY), out _);

            Assert.That(found, Is.True);
        }
    }
}
