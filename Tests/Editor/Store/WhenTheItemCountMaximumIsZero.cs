using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>A game with no limit of its own, and more Potions added than a slot's count can hold.</summary>
    internal sealed class WhenTheItemCountMaximumIsZero
    {
        private IInventoryStore m_Store;

        [SetUp]
        public void SetUp()
        {
            IMemoryService memory = Inventories.Memory(0);

            m_Store = Inventories.Store(memory);
            m_Store.AddItem(Inventories.POTION, 70000);
        }

        [Test]
        public void ThenASlotHoldsAsManyAsItsCountCan()
        {
            Assert.That(m_Store.GetSlotCount(0), Is.EqualTo(ushort.MaxValue));
        }
    }
}
