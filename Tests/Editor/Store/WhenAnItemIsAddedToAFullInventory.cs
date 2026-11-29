using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>Every slot holding one of an item of its own, and a Tent added.</summary>
    internal sealed class WhenAnItemIsAddedToAFullInventory
    {
        private const ulong FIRST_ITEM = 0x9000;

        private IInventoryStore m_Store;

        [SetUp]
        public void SetUp()
        {
            IMemoryService memory = Inventories.Memory(99);

            for (int slot = 0; slot < Inventories.SLOTS; slot++)
            {
                Inventories.Put(memory, slot, FIRST_ITEM + (ulong)slot, 1, 0);
            }

            m_Store = Inventories.Store(memory);
            m_Store.AddItem(Inventories.TENT, 1);
        }

        [Test]
        public void ThenNoneIsAdded()
        {
            Assert.That(m_Store.GetItemCount(Inventories.TENT), Is.Zero);
        }

        [Test]
        public void ThenEverySlotKeepsWhatItHeld()
        {
            ulong[] items = Inventories.Items(m_Store);

            Assert.That(items, Is.EqualTo(new[] { FIRST_ITEM, FIRST_ITEM + 1, FIRST_ITEM + 2, FIRST_ITEM + 3, FIRST_ITEM + 4, FIRST_ITEM + 5 }));
        }
    }
}
