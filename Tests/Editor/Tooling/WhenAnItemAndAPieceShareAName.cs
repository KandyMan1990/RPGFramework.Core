using System;
using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Databases;
using Object = UnityEngine.Object;

namespace RPGFramework.Core.Tests.Tooling
{
    /// <summary>An item named IronSword, as a piece of equipment is, both sold by the usual Armoury.</summary>
    internal sealed class WhenAnItemAndAPieceShareAName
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

            ItemAuthoring.AddItem(m_Items, EquipmentAuthoring.IRON_SWORD, string.Empty, string.Empty, ItemAuthoring.RECOVERY, false, true);
            ItemAuthoring.SetItemPrices(m_Items, 3, 10, 5);
            ShopAuthoring.AddWare(m_Asset, ShopAuthoring.ARMOURY_SHOP, GoodsSources.ITEMS, EquipmentAuthoring.IRON_SWORD, Array.Empty<string>());
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
            Object.DestroyImmediate(m_Items);
            Object.DestroyImmediate(m_Equipment);
        }

        [Test]
        public void ThenEachCanBeSold()
        {
            string[] problems = ShopExport.Problems(m_Asset, ShopAuthoring.Goods(m_Items, m_Equipment), ShopAuthoring.Bools(), new EveryKey());

            Assert.That(problems, Is.Empty);
        }
    }
}
