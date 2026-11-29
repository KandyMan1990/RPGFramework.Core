using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>
    /// The first slot empty, three Potions in the second and 98 Ethers in the third, the rest empty, and at most 99 of
    /// an item in a slot.
    /// </summary>
    internal sealed class WhenAnItemIsAdded
    {
        private IInventoryStore m_Store;

        [SetUp]
        public void SetUp()
        {
            IMemoryService memory = Inventories.Memory(99);

            Inventories.Put(memory, 1, Inventories.POTION, 3, 0);
            Inventories.Put(memory, 2, Inventories.ETHER, 98, 0);

            m_Store = Inventories.Store(memory);
        }

        [Test]
        public void ThenItGoesOntoTheSlotHoldingIt()
        {
            m_Store.AddItem(Inventories.POTION, 2);

            Assert.That(m_Store.GetSlotCount(1), Is.EqualTo(5));
        }

        [Test]
        public void ThenANewItemGoesIntoTheFirstEmptySlot()
        {
            m_Store.AddItem(Inventories.TENT, 1);

            Assert.That(m_Store.GetSlotItem(0), Is.EqualTo(Inventories.TENT));
            Assert.That(m_Store.GetSlotCount(0), Is.EqualTo(1));
        }

        [Test]
        public void ThenItStopsAtTheMaximum()
        {
            m_Store.AddItem(Inventories.ETHER, 5);

            Assert.That(m_Store.GetSlotCount(2), Is.EqualTo(99));
        }

        [Test]
        public void ThenANewItemStopsAtTheMaximum()
        {
            m_Store.AddItem(Inventories.TENT, 500);

            Assert.That(m_Store.GetSlotCount(0), Is.EqualTo(99));
        }

        [Test]
        public void ThenAddingNoneChangesNothing()
        {
            m_Store.AddItem(Inventories.TENT, 0);

            Assert.That(m_Store.GetSlotItem(0), Is.Zero);
        }
    }
}
