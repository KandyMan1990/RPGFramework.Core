using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>Three Potions in the second slot, the rest empty.</summary>
    internal sealed class WhenTheInventoryIsRead
    {
        private IInventoryStore m_Store;

        [SetUp]
        public void SetUp()
        {
            IMemoryService memory = Inventories.Memory(99);

            Inventories.Put(memory, 1, Inventories.POTION, 3, 0);

            m_Store = Inventories.Store(memory);
        }

        [Test]
        public void ThenItHasTheGamesSlots()
        {
            Assert.That(m_Store.SlotCount, Is.EqualTo(Inventories.SLOTS));
        }

        [Test]
        public void ThenASlotsItemIsRead()
        {
            Assert.That(m_Store.GetSlotItem(1), Is.EqualTo(Inventories.POTION));
        }

        [Test]
        public void ThenASlotsCountIsRead()
        {
            Assert.That(m_Store.GetSlotCount(1), Is.EqualTo(3));
        }

        [Test]
        public void ThenAnEmptySlotHoldsNothing()
        {
            Assert.That(m_Store.GetSlotItem(0), Is.Zero);
        }

        [Test]
        public void ThenAnItemsCountIsItsSlots()
        {
            Assert.That(m_Store.GetItemCount(Inventories.POTION), Is.EqualTo(3));
        }

        [Test]
        public void ThenAnItemThePartyDoesNotHaveCountsNone()
        {
            Assert.That(m_Store.GetItemCount(Inventories.TENT), Is.Zero);
        }
    }
}
