using RPGFramework.Core.Databases;
using RPGFramework.Core.Memory;

namespace RPGFramework.Core.Store
{
    /// <summary>
    /// The party's items as <see cref="CoreVariables.INVENTORY" /> holds them: a slot each, in the player's order, an
    /// item's name hash and how many, zero for an empty slot. An item has one slot, which adding stacks onto. A slot's
    /// other fields are the game's, moved with it.
    /// </summary>
    public interface IInventoryStore
    {
        /// <summary>How many slots the inventory has: the game's count.</summary>
        int SlotCount { get; }

        /// <summary>The item a slot holds, as its name's hash; zero for an empty slot.</summary>
        ulong GetSlotItem(int slot);

        /// <summary>How many of its item a slot holds.</summary>
        int GetSlotCount(int slot);

        /// <summary>How many of an item the party has.</summary>
        int GetItemCount(ulong item);

        /// <summary>
        /// Adds some of an item, or takes some away with a negative count. Added, they go onto the slot holding the item,
        /// else into the first empty slot, up to <see cref="CoreVariables.ITEM_COUNT_MAXIMUM" />; with no slot empty,
        /// nothing is added. Taken away, the slot is emptied when none are left.
        /// </summary>
        void AddItem(ulong item, int count);

        /// <summary>
        /// How many more of an item fit: the room on its own slot, else the most a slot holds while one is empty, else 0.
        /// </summary>
        int GetRoom(ulong item);

        /// <summary>Swaps two slots, an empty one too, each with its game's own fields.</summary>
        void SwapSlots(int first, int second);

        /// <summary>
        /// Orders the slots: the items <paramref name="items" /> has, in <paramref name="order" />; then the items it does
        /// not have, as a pack removed leaves them; then the empty slots. Slots the order calls equal keep their order.
        /// </summary>
        void Sort(IItemDatabase items, IItemSortOrder order);
    }

    /// <summary>
    /// Kept in <see cref="CoreVariables.INVENTORY" />, so a save holds the party's items and a new game starts from the
    /// map's defaults, and limited by the default of <see cref="CoreVariables.ITEM_COUNT_MAXIMUM" />.
    /// </summary>
    internal sealed class InventoryStore : IInventoryStore
    {
        private const int KNOWN   = 0;
        private const int UNKNOWN = 1;
        private const int EMPTY   = 2;

        private readonly InventorySlots m_Slots;

        public InventoryStore(IMemoryService memoryService, IVariableMap variableMap)
        {
            m_Slots = new InventorySlots(memoryService, variableMap, CoreVariables.INVENTORY);
        }

        int IInventoryStore.SlotCount => m_Slots.SlotCount;

        ulong IInventoryStore.GetSlotItem(int slot) => m_Slots.ItemIn(slot);

        int IInventoryStore.GetSlotCount(int slot) => m_Slots.CountIn(slot);

        int IInventoryStore.GetItemCount(ulong item) => m_Slots.CountOf(item);

        void IInventoryStore.AddItem(ulong item, int count)
        {
            m_Slots.Add(item, count);
        }

        int IInventoryStore.GetRoom(ulong item) => m_Slots.RoomFor(item);

        void IInventoryStore.SwapSlots(int first, int second)
        {
            m_Slots.Swap(first, second);
        }

        void IInventoryStore.Sort(IItemDatabase items, IItemSortOrder order)
        {
            int              slotCount   = m_Slots.SlotCount;
            byte[][]         slots       = new byte[slotCount][];
            int[]            groups      = new int[slotCount];
            ItemDefinition[] definitions = new ItemDefinition[slotCount];
            int[]            sorted      = new int[slotCount];

            for (int slot = 0; slot < slotCount; slot++)
            {
                ulong item = m_Slots.ItemIn(slot);

                slots[slot]  = m_Slots.ReadSlot(slot);
                sorted[slot] = slot;

                if (item == 0)
                {
                    groups[slot] = EMPTY;
                }
                else
                {
                    groups[slot] = items.TryGetDefinition(item, out definitions[slot]) ? KNOWN : UNKNOWN;
                }
            }

            // An insertion sort, so slots the order calls equal keep their order.
            for (int i = 1; i < slotCount; i++)
            {
                int slot = sorted[i];
                int j    = i - 1;

                while (j >= 0 && Compare(sorted[j], slot, groups, definitions, order) > 0)
                {
                    sorted[j + 1] = sorted[j];
                    j--;
                }

                sorted[j + 1] = slot;
            }

            for (int slot = 0; slot < slotCount; slot++)
            {
                m_Slots.WriteSlot(slot, slots[sorted[slot]]);
            }
        }

        private static int Compare(int first, int second, int[] groups, ItemDefinition[] definitions, IItemSortOrder order)
        {
            if (groups[first] != groups[second])
            {
                return groups[first].CompareTo(groups[second]);
            }

            return groups[first] == KNOWN ? order.Compare(definitions[first], definitions[second]) : 0;
        }
    }
}
