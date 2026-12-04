using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Store;

namespace RPGFramework.Core.Tests.Items
{
    /// <summary>A Potion used on the member in record 2, whom its effect changes.</summary>
    internal sealed class WhenAnItemIsUsedOnAMember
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

            m_Result = service.Use(ItemUses.Potion(ItemTarget.One, true), new[] { 2 });
        }

        [Test]
        public void ThenItIsUsed()
        {
            Assert.That(m_Result.Used, Is.True);
        }

        [Test]
        public void ThenItsEffectIsUsedOnTheMember()
        {
            Assert.That(m_Effect.Used, Is.EqualTo(new[] { 2 }));
        }

        [Test]
        public void ThenOneIsTakenAway()
        {
            Assert.That(m_Inventory.GetItemCount(Inventories.POTION), Is.EqualTo(ItemUses.POTIONS - 1));
        }

        [Test]
        public void ThenThereIsNoOutcome()
        {
            Assert.That(m_Result.Outcome, Is.Zero);
        }
    }
}
