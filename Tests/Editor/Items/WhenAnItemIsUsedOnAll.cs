using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Store;

namespace RPGFramework.Core.Tests.Items
{
    /// <summary>A Potion used on records 0, 1 and 2 at once, its effect changing the first and the last.</summary>
    internal sealed class WhenAnItemIsUsedOnAll
    {
        private FakeItemEffect  m_Effect;
        private IInventoryStore m_Inventory;
        private ItemUseResult   m_Result;

        [SetUp]
        public void SetUp()
        {
            IMemoryService memory = ItemUses.Memory(ItemUses.POTIONS);

            m_Effect    = new FakeItemEffect(true, new[] { 0, 2 }, 0);
            m_Inventory = Inventories.Store(memory);

            IItemUseService service = ItemUses.Service(m_Inventory, m_Effect);

            m_Result = service.Use(ItemUses.Potion(ItemTarget.All, true), new[] { 0, 1, 2 });
        }

        [Test]
        public void ThenItsEffectIsUsedOnEachMemberItChanges()
        {
            Assert.That(m_Effect.Used, Is.EqualTo(new[] { 0, 2 }));
        }

        [Test]
        public void ThenOnlyOneIsTakenAway()
        {
            Assert.That(m_Result.Used, Is.True);
            Assert.That(m_Inventory.GetItemCount(Inventories.POTION), Is.EqualTo(ItemUses.POTIONS - 1));
        }
    }
}
