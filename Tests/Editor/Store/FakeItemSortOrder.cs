using System;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>A game's own order, as a comparison.</summary>
    internal sealed class FakeItemSortOrder : IItemSortOrder
    {
        private readonly Func<ItemDefinition, ItemDefinition, int> m_Compare;

        internal FakeItemSortOrder(Func<ItemDefinition, ItemDefinition, int> compare)
        {
            m_Compare = compare;
        }

        int IItemSortOrder.Compare(ItemDefinition first, ItemDefinition second) => m_Compare(first, second);
    }
}
