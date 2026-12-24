using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Tooling;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>The usual equipment database's IronSword, which has both prices, exported and read back.</summary>
    internal sealed class WhenAPieceWithPricesIsExported
    {
        private EquipmentDatabaseAsset m_Asset;
        private IEquipmentDatabase     m_Database;
        private IGoodsDefinition       m_IronSword;

        [SetUp]
        public void SetUp()
        {
            m_Asset = EquipmentAuthoring.Usual(null);

            byte[] file = EquipmentExport.Write(m_Asset, new FakeIconEncoder(1), new EveryKey());

            m_Database = EquipmentFile.Read(file);
            m_Database.TryGetDefinition(Fnv1a64.Hash(EquipmentAuthoring.IRON_SWORD), out EquipmentDefinition ironSword);

            m_IronSword = ironSword;
        }

        [TearDown]
        public void TearDown()
        {
            m_Database.Dispose();
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenItsPriceComesBack()
        {
            Assert.That(m_IronSword.Price, Is.EqualTo(EquipmentAuthoring.IRON_SWORD_PRICE));
        }

        [Test]
        public void ThenItsSellPriceComesBack()
        {
            Assert.That(m_IronSword.SellPrice, Is.EqualTo(EquipmentAuthoring.IRON_SWORD_SELL_PRICE));
        }

        [Test]
        public void ThenAShopReadsItsNameAndKeys()
        {
            ulong name        = Fnv1a64.Hash(EquipmentAuthoring.IRON_SWORD);
            ulong nameKey     = Fnv1a64.Hash(EquipmentAuthoring.IRON_SWORD_NAME);
            ulong description = Fnv1a64.Hash(EquipmentAuthoring.IRON_SWORD_DESCRIPTION);
            ulong kind        = Fnv1a64.Hash(EquipmentAuthoring.SWORD);

            Assert.That(new[] { m_IronSword.Name, m_IronSword.NameKey, m_IronSword.DescriptionKey, m_IronSword.Kind }, Is.EqualTo(new[] { name, nameKey, description, kind }));
        }
    }
}
