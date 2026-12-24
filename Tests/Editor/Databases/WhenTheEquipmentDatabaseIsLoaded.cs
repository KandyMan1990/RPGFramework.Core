using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Tooling;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>The usual equipment database exported, and loaded through the loader from a file held in memory.</summary>
    internal sealed class WhenTheEquipmentDatabaseIsLoaded
    {
        private const string LOCATION = "StreamingAssets/Equipment.bin";

        private EquipmentDatabaseAsset   m_Asset;
        private FakeStreamingAssetLoader m_StreamingAssets;
        private IEquipmentDatabase       m_Database;

        [SetUp]
        public void SetUp()
        {
            m_Asset = EquipmentAuthoring.Usual(null);

            byte[] file = EquipmentExport.Write(m_Asset, new FakeIconEncoder(1), new EveryKey());

            m_StreamingAssets = new FakeStreamingAssetLoader(file);

            IEquipmentDatabaseLoader loader = new EquipmentDatabaseLoader(m_StreamingAssets, LOCATION);

            m_Database = loader.LoadAsync().GetAwaiter().GetResult();
        }

        [TearDown]
        public void TearDown()
        {
            m_Database.Dispose();
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenItIsReadFromTheEquipmentFile()
        {
            Assert.That(m_StreamingAssets.Asked, Is.EqualTo(LOCATION));
        }

        [Test]
        public void ThenItHoldsThePieces()
        {
            ulong ironSword = Fnv1a64.Hash(EquipmentAuthoring.IRON_SWORD);
            bool  found     = m_Database.TryGetDefinition(ironSword, out _);

            Assert.That(found, Is.True);
        }
    }
}
