using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Tooling;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>The usual database's Potion, which has both prices, and its Key, which has neither, exported and read back.</summary>
    internal sealed class WhenAnItemWithPricesIsExported
    {
        private ItemDatabaseAsset m_Asset;
        private IItemDatabase     m_Database;
        private IGoodsDefinition  m_Potion;
        private IGoodsDefinition  m_Key;

        [SetUp]
        public void SetUp()
        {
            m_Asset = ItemAuthoring.Usual(null);

            byte[] file = ItemExport.Write(m_Asset, new FakeIconEncoder(1), new EveryKey());

            m_Database = ItemFile.Read(file);
            m_Database.TryGetDefinition(Fnv1a64.Hash(ItemAuthoring.POTION), out ItemDefinition potion);
            m_Database.TryGetDefinition(Fnv1a64.Hash(ItemAuthoring.KEY), out ItemDefinition key);

            m_Potion = potion;
            m_Key    = key;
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
            Assert.That(m_Potion.Price, Is.EqualTo(ItemAuthoring.POTION_PRICE));
        }

        [Test]
        public void ThenItsSellPriceComesBack()
        {
            Assert.That(m_Potion.SellPrice, Is.EqualTo(ItemAuthoring.POTION_SELL_PRICE));
        }

        [Test]
        public void ThenOneWithNoPricesHoldsNone()
        {
            Assert.That(new[] { m_Key.Price, m_Key.SellPrice }, Is.EqualTo(new[] { 0u, 0u }));
        }

        [Test]
        public void ThenAShopReadsItsNameAndKeys()
        {
            ulong name        = Fnv1a64.Hash(ItemAuthoring.POTION);
            ulong nameKey     = Fnv1a64.Hash(ItemAuthoring.POTION_NAME);
            ulong description = Fnv1a64.Hash(ItemAuthoring.POTION_DESCRIPTION);
            ulong kind        = Fnv1a64.Hash(ItemAuthoring.RECOVERY);

            Assert.That(new[] { m_Potion.Name, m_Potion.NameKey, m_Potion.DescriptionKey, m_Potion.Kind }, Is.EqualTo(new[] { name, nameKey, description, kind }));
        }
    }
}
