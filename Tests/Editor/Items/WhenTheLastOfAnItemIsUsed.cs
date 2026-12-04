using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Store;

namespace RPGFramework.Core.Tests.Items
{
    /// <summary>The one Potion left used on the member in record 0.</summary>
    internal sealed class WhenTheLastOfAnItemIsUsed
    {
        private IInventoryStore m_Inventory;

        [SetUp]
        public void SetUp()
        {
            IMemoryService memory = ItemUses.Memory(1);
            FakeItemEffect effect = new FakeItemEffect(true, new[] { 0 }, 0);

            m_Inventory = Inventories.Store(memory);

            IItemUseService service = ItemUses.Service(m_Inventory, effect);

            service.Use(ItemUses.Potion(ItemTarget.One, true), new[] { 0 });
        }

        [Test]
        public void ThenItsSlotIsEmptied()
        {
            Assert.That(m_Inventory.GetSlotItem(0), Is.Zero);
            Assert.That(m_Inventory.GetSlotCount(0), Is.Zero);
        }
    }
}
