using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Tooling;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>The usual database exported, and loaded through the loader from a file held in memory.</summary>
    internal sealed class WhenTheItemDatabaseIsLoaded
    {
        private const string LOCATION = "StreamingAssets/Items.bin";

        private Sprite                   m_Icon;
        private ItemDatabaseAsset        m_Asset;
        private FakeStreamingAssetLoader m_StreamingAssets;
        private IItemDatabase            m_Database;

        [SetUp]
        public void SetUp()
        {
            m_Icon  = ItemAuthoring.Icon();
            m_Asset = ItemAuthoring.Usual(m_Icon);

            byte[] file = ItemExport.Write(m_Asset, new FakeIconEncoder(1), new EveryKey());

            m_StreamingAssets = new FakeStreamingAssetLoader(file);

            IItemDatabaseLoader loader = new ItemDatabaseLoader(m_StreamingAssets, LOCATION);

            m_Database = loader.LoadAsync().GetAwaiter().GetResult();
        }

        [TearDown]
        public void TearDown()
        {
            m_Database.Dispose();
            Object.DestroyImmediate(m_Asset);
            ItemAuthoring.Destroy(m_Icon);
        }

        [Test]
        public void ThenItIsReadFromTheItemFile()
        {
            Assert.That(m_StreamingAssets.Asked, Is.EqualTo(LOCATION));
        }

        [Test]
        public void ThenItHoldsTheItems()
        {
            ulong potion = Fnv1a64.Hash(ItemAuthoring.POTION);
            bool  found  = m_Database.TryGetDefinition(potion, out _);

            Assert.That(found, Is.True);
        }
    }
}
