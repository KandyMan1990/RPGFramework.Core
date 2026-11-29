using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>Three Potions in the second slot, the rest empty.</summary>
    internal sealed class WhenAnItemIsTakenAway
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
        public void ThenTheCountFalls()
        {
            m_Store.AddItem(Inventories.POTION, -2);

            Assert.That(m_Store.GetSlotCount(1), Is.EqualTo(1));
            Assert.That(m_Store.GetSlotItem(1), Is.EqualTo(Inventories.POTION));
        }

        [Test]
        public void ThenTheSlotIsEmptiedWhenNoneAreLeft()
        {
            m_Store.AddItem(Inventories.POTION, -3);

            Assert.That(m_Store.GetSlotItem(1), Is.Zero);
            Assert.That(m_Store.GetSlotCount(1), Is.Zero);
        }

        [Test]
        public void ThenTakingMoreThanItHoldsEmptiesIt()
        {
            m_Store.AddItem(Inventories.POTION, -10);

            Assert.That(m_Store.GetSlotItem(1), Is.Zero);
        }

        [Test]
        public void ThenTakingAnItemThePartyDoesNotHaveChangesNothing()
        {
            m_Store.AddItem(Inventories.TENT, -1);

            Assert.That(m_Store.GetItemCount(Inventories.POTION), Is.EqualTo(3));
            Assert.That(m_Store.GetSlotItem(0), Is.Zero);
        }
    }
}
