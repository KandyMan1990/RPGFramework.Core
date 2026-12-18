using System;
using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Databases;
using Object = UnityEngine.Object;

namespace RPGFramework.Core.Tests.Tooling
{
    /// <summary>
    /// The usual shop database, which can be exported, checked against the usual items and equipment, each test giving it
    /// one flaw that stops the export.
    /// </summary>
    internal sealed class WhenAShopDatabaseIsChecked
    {
        private ShopDatabaseAsset      m_Asset;
        private ItemDatabaseAsset      m_Items;
        private EquipmentDatabaseAsset m_Equipment;

        [SetUp]
        public void SetUp()
        {
            m_Asset     = ShopAuthoring.Usual();
            m_Items     = ItemAuthoring.Usual(null);
            m_Equipment = EquipmentAuthoring.Usual(null);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
            Object.DestroyImmediate(m_Items);
            Object.DestroyImmediate(m_Equipment);
        }

        [Test]
        public void ThenTheUsualDatabaseHasNoProblems()
        {
            Assert.That(Problems(), Is.Empty);
        }

        [Test]
        public void ThenAShopWithNoNameIsAProblem()
        {
            ShopAuthoring.SetShopText(m_Asset, ShopAuthoring.ARMOURY_SHOP, ShopEntry.NAME, string.Empty);

            Assert.That(Problems(), Is.EqualTo(new[] { "Shop 1 has no name" }));
        }

        [Test]
        public void ThenASharedNameIsAProblem()
        {
            ShopAuthoring.SetShopText(m_Asset, ShopAuthoring.ARMOURY_SHOP, ShopEntry.NAME, ShopAuthoring.GENERAL_STORE);

            Assert.That(Problems(), Is.EqualTo(new[] { "Shops 0 and 1 are both named GeneralStore" }));
        }

        [Test]
        public void ThenAKeyNotWrittenSheetSlashKeyIsAProblem()
        {
            ShopAuthoring.SetShopText(m_Asset, ShopAuthoring.ARMOURY_SHOP, ShopEntry.NAME_KEY, "Armoury");

            Assert.That(Problems(), Is.EqualTo(new[] { "Armoury's name key 'Armoury' is not written Sheet/Key" }));
        }

        [Test]
        public void ThenAWareLeftEmptyIsAProblem()
        {
            SetTent(GoodsSources.ITEMS, string.Empty);

            Assert.That(Problems(), Is.EqualTo(new[] { "GeneralStore's ware 1 names nothing" }));
        }

        [Test]
        public void ThenAnUnknownWareIsAProblem()
        {
            SetTent(GoodsSources.ITEMS, "Elixir");

            Assert.That(Problems(), Is.EqualTo(new[] { "GeneralStore sells Items/Elixir, which the project does not have" }));
        }

        [Test]
        public void ThenAWareNamedAmongTheOtherGoodsIsAProblem()
        {
            SetTent(GoodsSources.EQUIPMENT, ItemAuthoring.TENT);

            Assert.That(Problems(), Is.EqualTo(new[] { "GeneralStore sells Equipment/Tent, which the project does not have" }));
        }

        [Test]
        public void ThenAnUnknownKindOfGoodsIsAProblem()
        {
            SetTent("Runes", "Fire");

            Assert.That(Problems(), Is.EqualTo(new[] { "GeneralStore sells Runes/Fire, where the project has no goods called Runes" }));
        }

        [Test]
        public void ThenAWareListedTwiceIsAProblem()
        {
            SetTent(GoodsSources.ITEMS, ItemAuthoring.POTION);

            Assert.That(Problems(), Is.EqualTo(new[] { "GeneralStore sells Items/Potion more than once" }));
        }

        [Test]
        public void ThenAWareWithNoPriceIsAProblem()
        {
            SetTent(GoodsSources.EQUIPMENT, EquipmentAuthoring.OAK_ROD);

            Assert.That(Problems(), Is.EqualTo(new[] { "GeneralStore sells Equipment/OakRod, which has no price" }));
        }

        [Test]
        public void ThenAnUnknownBoolIsAProblem()
        {
            ShopAuthoring.SetWare(m_Asset, ShopAuthoring.GENERAL_STORE_SHOP, ShopAuthoring.TENT_WARE, GoodsSources.ITEMS, ItemAuthoring.TENT, new[] { "Money" });

            Assert.That(Problems(), Is.EqualTo(new[] { "GeneralStore's Items/Tent is shown when Money holds, which is not a single Bool of the variable map outside Temp" }));
        }

        [Test]
        public void ThenABoolLeftAtNoneIsAProblem()
        {
            ShopAuthoring.SetWare(m_Asset, ShopAuthoring.GENERAL_STORE_SHOP, ShopAuthoring.TENT_WARE, GoodsSources.ITEMS, ItemAuthoring.TENT, new[] { string.Empty });

            Assert.That(Problems(), Is.EqualTo(new[] { "GeneralStore's Items/Tent is shown when nothing holds, a row of its Shown When left at None" }));
        }

        private string[] Problems() => ShopExport.Problems(m_Asset, ShopAuthoring.Goods(m_Items, m_Equipment), ShopAuthoring.Bools(), new EveryKey());

        // The GeneralStore's second ware made another, always on sale.
        private void SetTent(string source, string name)
        {
            ShopAuthoring.SetWare(m_Asset, ShopAuthoring.GENERAL_STORE_SHOP, ShopAuthoring.TENT_WARE, source, name, Array.Empty<string>());
        }
    }
}
