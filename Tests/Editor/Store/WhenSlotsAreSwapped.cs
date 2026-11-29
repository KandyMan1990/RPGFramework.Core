using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>Three Potions aged 7 in the second slot and 98 Ethers aged 9 in the third, the first slot empty.</summary>
    internal sealed class WhenSlotsAreSwapped
    {
        private IMemoryService  m_Memory;
        private IInventoryStore m_Store;

        [SetUp]
        public void SetUp()
        {
            m_Memory = Inventories.Memory(99);

            Inventories.Put(m_Memory, 1, Inventories.POTION, 3, 7);
            Inventories.Put(m_Memory, 2, Inventories.ETHER, 98, 9);

            m_Store = Inventories.Store(m_Memory);
        }

        [Test]
        public void ThenTheItemsChangePlaces()
        {
            m_Store.SwapSlots(1, 2);

            Assert.That(m_Store.GetSlotItem(1), Is.EqualTo(Inventories.ETHER));
            Assert.That(m_Store.GetSlotItem(2), Is.EqualTo(Inventories.POTION));
        }

        [Test]
        public void ThenTheirCountsGoWithThem()
        {
            m_Store.SwapSlots(1, 2);

            Assert.That(m_Store.GetSlotCount(1), Is.EqualTo(98));
            Assert.That(m_Store.GetSlotCount(2), Is.EqualTo(3));
        }

        [Test]
        public void ThenTheGamesOwnFieldsGoWithThem()
        {
            m_Store.SwapSlots(1, 2);

            Assert.That(Inventories.AgeIn(m_Memory, 1), Is.EqualTo(9));
            Assert.That(Inventories.AgeIn(m_Memory, 2), Is.EqualTo(7));
        }

        [Test]
        public void ThenAnItemCanBeMovedIntoAnEmptySlot()
        {
            m_Store.SwapSlots(1, 0);

            Assert.That(m_Store.GetSlotItem(0), Is.EqualTo(Inventories.POTION));
            Assert.That(m_Store.GetSlotItem(1), Is.Zero);
        }
    }
}
