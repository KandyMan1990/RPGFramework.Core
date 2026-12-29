using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>The usual shop database exported and read back as a player reads it.</summary>
    internal sealed class WhenAShopDatabaseIsExported
    {
        private ShopDatabaseAsset m_Asset;
        private IShopDatabase     m_Database;
        private ShopDefinition    m_GeneralStore;
        private ShopDefinition    m_Armoury;

        [SetUp]
        public void SetUp()
        {
            m_Asset = ShopAuthoring.Usual();

            byte[] file = ShopExport.Write(m_Asset);

            m_Database = ShopFile.Read(file);
            m_Database.TryGetDefinition(Fnv1a64.Hash(ShopAuthoring.GENERAL_STORE), out m_GeneralStore);
            m_Database.TryGetDefinition(Fnv1a64.Hash(ShopAuthoring.ARMOURY), out m_Armoury);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenEachShopComesBack()
        {
            ulong generalStore = Fnv1a64.Hash(ShopAuthoring.GENERAL_STORE);
            ulong armoury      = Fnv1a64.Hash(ShopAuthoring.ARMOURY);

            Assert.That(new[] { m_GeneralStore.Shop, m_Armoury.Shop }, Is.EqualTo(new[] { generalStore, armoury }));
        }

        [Test]
        public void ThenAShopHoldsItsNameKey()
        {
            ulong name = Fnv1a64.Hash(ShopAuthoring.GENERAL_STORE_NAME);

            Assert.That(m_GeneralStore.NameKey, Is.EqualTo(name));
        }

        [Test]
        public void ThenItsWaresKeepTheirOrder()
        {
            ulong chainMail = Fnv1a64.Hash(EquipmentAuthoring.CHAIN_MAIL);
            ulong potion    = Fnv1a64.Hash(ItemAuthoring.POTION);
            ulong ironSword = Fnv1a64.Hash(EquipmentAuthoring.IRON_SWORD);

            Assert.That(m_Armoury.Wares.Count, Is.EqualTo(3));
            Assert.That(new[] { m_Armoury.Wares[0].Goods, m_Armoury.Wares[1].Goods, m_Armoury.Wares[2].Goods }, Is.EqualTo(new[] { chainMail, potion, ironSword }));
        }

        [Test]
        public void ThenAWareSaysWhichGoodsItIsOneOf()
        {
            ulong chainMail = m_Armoury.Wares[0].Source;
            ulong potion    = m_Armoury.Wares[1].Source;

            Assert.That(new[] { chainMail, potion }, Is.EqualTo(new[] { GoodsSources.Equipment, GoodsSources.Items }));
        }

        [Test]
        public void ThenWhatAWareIsShownForComesBack()
        {
            string[] tent = m_GeneralStore.Wares[ShopAuthoring.TENT_WARE].ShownWhen;

            Assert.That(tent, Is.EqualTo(new[] { ShopAuthoring.RARE_WARES, ShopAuthoring.CHAPTER_TWO }));
        }

        [Test]
        public void ThenAWareAlwaysOnSaleIsShownForNothing()
        {
            string[] potion = m_GeneralStore.Wares[ShopAuthoring.POTION_WARE].ShownWhen;

            Assert.That(potion, Is.Empty);
        }

        [Test]
        public void ThenTheTradeSoundComesBack()
        {
            Assert.That(m_Database.TradeSound, Is.EqualTo(ShopAuthoring.TRADE_SOUND));
        }

        [Test]
        public void ThenEverySheetTheNamesAreInIsNamedOnceInOrder()
        {
            Assert.That(m_Database.Sheets, Is.EqualTo(new[] { Fnv1a64.Hash("Shops"), Fnv1a64.Hash("Town") }));
        }

        [Test]
        public void ThenAShopTheDatabaseDoesNotHaveIsNotFound()
        {
            bool found = m_Database.TryGetDefinition(Fnv1a64.Hash("Bakery"), out ShopDefinition definition);

            Assert.That(found, Is.False);
            Assert.That(definition, Is.Null);
        }
    }
}
