using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Tooling;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>The usual equipment database's ChainMail, whose entry names no one, exported and read back.</summary>
    internal sealed class WhenAPieceNamesNoOne
    {
        private EquipmentDatabaseAsset m_Asset;
        private IEquipmentDatabase     m_Database;
        private EquipmentDefinition    m_ChainMail;

        [SetUp]
        public void SetUp()
        {
            m_Asset = EquipmentAuthoring.Usual(null);

            byte[] file = EquipmentExport.Write(m_Asset, new FakeIconEncoder(1), new EveryKey());

            m_Database = EquipmentFile.Read(file);
            m_Database.TryGetDefinition(Fnv1a64.Hash(EquipmentAuthoring.CHAIN_MAIL), out m_ChainMail);
        }

        [TearDown]
        public void TearDown()
        {
            m_Database.Dispose();
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenAnyoneCanWearIt()
        {
            bool hero     = m_ChainMail.CanBeWornBy(Fnv1a64.Hash(EquipmentAuthoring.HERO));
            bool mage     = m_ChainMail.CanBeWornBy(Fnv1a64.Hash(EquipmentAuthoring.MAGE));
            bool stranger = m_ChainMail.CanBeWornBy(Fnv1a64.Hash("Stranger"));

            Assert.That(hero && mage && stranger, Is.True);
        }
    }
}
