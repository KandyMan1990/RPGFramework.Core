using System;
using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Store;

namespace RPGFramework.Core.Tests.Items
{
    /// <summary>An item used on no one, as one that starts a battle is, its effect answering an outcome of 3.</summary>
    internal sealed class WhenAnItemWithNoTargetIsUsed
    {
        private const byte OUTCOME = 3;

        private FakeItemEffect  m_Effect;
        private IInventoryStore m_Inventory;
        private ItemUseResult   m_Result;

        [SetUp]
        public void SetUp()
        {
            IMemoryService memory = ItemUses.Memory(ItemUses.POTIONS);

            m_Effect    = new FakeItemEffect(true, Array.Empty<int>(), OUTCOME);
            m_Inventory = Inventories.Store(memory);

            IItemUseService service = ItemUses.Service(m_Inventory, m_Effect);

            m_Result = service.Use(ItemUses.Potion(ItemTarget.None, true), Array.Empty<int>());
        }

        [Test]
        public void ThenItsEffectIsUsedOnceOnNoOne()
        {
            Assert.That(m_Effect.Used, Is.EqualTo(new[] { -1 }));
        }

        [Test]
        public void ThenItsOutcomeIsPassedOn()
        {
            Assert.That(m_Result.Outcome, Is.EqualTo(OUTCOME));
        }

        [Test]
        public void ThenOneIsTakenAway()
        {
            Assert.That(m_Result.Used, Is.True);
            Assert.That(m_Inventory.GetItemCount(Inventories.POTION), Is.EqualTo(ItemUses.POTIONS - 1));
        }
    }
}
