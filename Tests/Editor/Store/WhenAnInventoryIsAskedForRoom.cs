using NUnit.Framework;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>At most 99 of an item: five slots holding 40 Potions, 99 Ethers and three others, the last slot empty or not.</summary>
    internal sealed class WhenAnInventoryIsAskedForRoom
    {
        private const ushort MAXIMUM   = 99;
        private const ushort POTIONS   = 40;
        private const int    LAST_SLOT = Inventories.SLOTS - 1;

        private IMemoryService  m_Memory;
        private IInventoryStore m_Store;

        [SetUp]
        public void SetUp()
        {
            m_Memory = Inventories.Memory(MAXIMUM);
            m_Store  = Inventories.Store(m_Memory);

            Inventories.Put(m_Memory, 0, Inventories.POTION, POTIONS, 0);
            Inventories.Put(m_Memory, 1, Inventories.ETHER, MAXIMUM, 0);
            Inventories.Put(m_Memory, 2, 0x9001, 1, 0);
            Inventories.Put(m_Memory, 3, 0x9002, 1, 0);
            Inventories.Put(m_Memory, 4, 0x9003, 1, 0);
        }

        [Test]
        public void ThenItIsWhatItsSlotCanHold()
        {
            Assert.That(m_Store.GetRoom(Inventories.POTION), Is.EqualTo(MAXIMUM - POTIONS));
        }

        [Test]
        public void ThenAnEmptySlotCounts()
        {
            Assert.That(m_Store.GetRoom(Inventories.TENT), Is.EqualTo(MAXIMUM));
        }

        [Test]
        public void ThenAnItemAtItsMostHasNone()
        {
            Assert.That(m_Store.GetRoom(Inventories.ETHER), Is.Zero);
        }

        [Test]
        public void ThenAFullInventoryHasNone()
        {
            Inventories.Put(m_Memory, LAST_SLOT, Inventories.KEY, 1, 0);

            Assert.That(m_Store.GetRoom(Inventories.TENT), Is.Zero);
        }
    }
}
