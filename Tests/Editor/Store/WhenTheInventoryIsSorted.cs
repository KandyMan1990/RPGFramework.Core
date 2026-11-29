using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>
    /// The slots holding nothing, a Key, Lost, a Tent aged 4 with two in it, an Ether and a Potion, sorted with Core's
    /// order — the Key listed before the Ether in the database, but of the kind after it.
    /// </summary>
    internal sealed class WhenTheInventoryIsSorted
    {
        private IMemoryService  m_Memory;
        private IInventoryStore m_Store;
        private IItemDatabase   m_Database;

        [SetUp]
        public void SetUp()
        {
            m_Memory = Inventories.Memory(99);

            Inventories.Put(m_Memory, 1, Inventories.KEY, 1, 0);
            Inventories.Put(m_Memory, 2, Inventories.LOST, 1, 0);
            Inventories.Put(m_Memory, 3, Inventories.TENT, 2, 4);
            Inventories.Put(m_Memory, 4, Inventories.ETHER, 1, 0);
            Inventories.Put(m_Memory, 5, Inventories.POTION, 1, 0);

            m_Store    = Inventories.Store(m_Memory);
            m_Database = Inventories.Database();
        }

        [Test]
        public void ThenTheItemsAreInTheirKindsOrderThenTheDatabases()
        {
            m_Store.Sort(m_Database, new ItemSortOrder());

            ulong[] items = Inventories.Items(m_Store);

            Assert.That(FirstFour(items), Is.EqualTo(new[] { Inventories.POTION, Inventories.ETHER, Inventories.TENT, Inventories.KEY }));
        }

        [Test]
        public void ThenAnItemTheDatabaseDoesNotHaveComesAfterThem()
        {
            m_Store.Sort(m_Database, new ItemSortOrder());

            Assert.That(m_Store.GetSlotItem(4), Is.EqualTo(Inventories.LOST));
        }

        [Test]
        public void ThenTheEmptySlotsComeLast()
        {
            m_Store.Sort(m_Database, new ItemSortOrder());

            Assert.That(m_Store.GetSlotItem(5), Is.Zero);
        }

        [Test]
        public void ThenEachSlotKeepsItsCountAndFields()
        {
            m_Store.Sort(m_Database, new ItemSortOrder());

            Assert.That(m_Store.GetSlotCount(2), Is.EqualTo(2));
            Assert.That(Inventories.AgeIn(m_Memory, 2), Is.EqualTo(4));
        }

        [Test]
        public void ThenAGamesOwnOrderIsUsedInItsPlace()
        {
            FakeItemSortOrder backwards = new FakeItemSortOrder((first, second) => second.Order.CompareTo(first.Order));

            m_Store.Sort(m_Database, backwards);

            ulong[] items = Inventories.Items(m_Store);

            Assert.That(FirstFour(items), Is.EqualTo(new[] { Inventories.TENT, Inventories.ETHER, Inventories.KEY, Inventories.POTION }));
        }

        [Test]
        public void ThenItemsTheOrderCallsEqualKeepTheirOrder()
        {
            FakeItemSortOrder none = new FakeItemSortOrder((first, second) => 0);

            m_Store.Sort(m_Database, none);

            ulong[] items = Inventories.Items(m_Store);

            Assert.That(FirstFour(items), Is.EqualTo(new[] { Inventories.KEY, Inventories.TENT, Inventories.ETHER, Inventories.POTION }));
        }

        private static ulong[] FirstFour(ulong[] items)
        {
            return new[] { items[0], items[1], items[2], items[3] };
        }
    }
}
