using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Store;

namespace RPGFramework.Core.Tests.Items
{
    /// <summary>A Potion chosen for the member in record 1, whom its effect would not change, as a heal at full health.</summary>
    internal sealed class WhenAnItemChangesNoOne
    {
        private FakeItemEffect  m_Effect;
        private IInventoryStore m_Inventory;
        private ItemUseResult   m_Result;

        [SetUp]
        public void SetUp()
        {
            IMemoryService memory = ItemUses.Memory(ItemUses.POTIONS);

            m_Effect    = new FakeItemEffect(true, new[] { 2 }, 0);
            m_Inventory = Inventories.Store(memory);

            IItemUseService service = ItemUses.Service(m_Inventory, m_Effect);

            m_Result = service.Use(ItemUses.Potion(ItemTarget.One, true), new[] { 1 });
        }

        [Test]
        public void ThenItIsNotUsed()
        {
            Assert.That(m_Result.Used, Is.False);
            Assert.That(m_Effect.Used, Is.Empty);
        }

        [Test]
        public void ThenNoneIsTakenAway()
        {
            Assert.That(m_Inventory.GetItemCount(Inventories.POTION), Is.EqualTo(ItemUses.POTIONS));
        }
    }
}
