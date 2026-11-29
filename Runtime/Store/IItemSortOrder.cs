using RPGFramework.Core.Databases;

namespace RPGFramework.Core.Store
{
    /// <summary>
    /// The order <see cref="IInventoryStore.Sort" /> puts the items in. Core binds one by kind, then by the database's
    /// order; a game binds its own in its place — by name, or by how many through
    /// <see cref="IInventoryStore.GetItemCount" />.
    /// </summary>
    public interface IItemSortOrder
    {
        /// <summary>Below zero to put <paramref name="first" /> before <paramref name="second" />, above zero to put it after, zero to leave them as they are.</summary>
        int Compare(ItemDefinition first, ItemDefinition second);
    }

    /// <summary>
    /// The kinds in the order the database declares them, and within a kind the items in theirs, so a designer orders
    /// each kind's items, and a pack's items, listed after the base game's, still sort among their own kind.
    /// </summary>
    internal sealed class ItemSortOrder : IItemSortOrder
    {
        int IItemSortOrder.Compare(ItemDefinition first, ItemDefinition second)
        {
            int kinds = first.KindOrder.CompareTo(second.KindOrder);

            return kinds != 0 ? kinds : first.Order.CompareTo(second.Order);
        }
    }
}
