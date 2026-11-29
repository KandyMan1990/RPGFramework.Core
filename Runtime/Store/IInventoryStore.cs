using RPGFramework.Core.Databases;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using Unity.Mathematics;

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

        private readonly IMemoryService m_MemoryService;
        private readonly int            m_InventoryOffset;
        private readonly int            m_SlotCount;
        private readonly int            m_SlotSize;
        private readonly int            m_ItemOffset;
        private readonly int            m_CountOffset;
        private readonly ushort         m_MaximumAddress;

        public InventoryStore(IMemoryService memoryService, IVariableMap variableMap)
        {
            variableMap.TryGetVariable(CoreVariables.INVENTORY,          out VariableDefinition inventory);
            variableMap.TryGetVariable(CoreVariables.ITEM_COUNT_MAXIMUM, out VariableDefinition maximum);

            m_MemoryService   = memoryService;
            m_InventoryOffset = inventory.Offset;
            m_SlotCount       = inventory.Count;
            m_SlotSize        = inventory.ElementSize;
            m_ItemOffset      = inventory.GetFieldOffset(CoreVariables.INVENTORY_ITEM);
            m_CountOffset     = inventory.GetFieldOffset(CoreVariables.INVENTORY_COUNT);
            m_MaximumAddress  = (ushort)maximum.Offset;
        }

        int IInventoryStore.SlotCount => m_SlotCount;

        ulong IInventoryStore.GetSlotItem(int slot) => ItemIn(slot);

        int IInventoryStore.GetSlotCount(int slot) => CountIn(slot);

        int IInventoryStore.GetItemCount(ulong item)
        {
            int slot = SlotOf(item);

            return slot < 0 ? 0 : CountIn(slot);
        }

        void IInventoryStore.AddItem(ulong item, int count)
        {
            int slot = SlotOf(item);

            if (count > 0)
            {
                Add(slot, item, count);
            }
            else if (count < 0 && slot >= 0)
            {
                TakeAway(slot, -(long)count);
            }
        }

        void IInventoryStore.SwapSlots(int first, int second)
        {
            int firstStart  = SlotAt(first);
            int secondStart = SlotAt(second);

            for (int i = 0; i < m_SlotSize; i++)
            {
                ushort firstAddress  = (ushort)(firstStart + i);
                ushort secondAddress = (ushort)(secondStart + i);

                byte firstByte  = m_MemoryService.ReadByte(MemoryBank.Persistent, firstAddress);
                byte secondByte = m_MemoryService.ReadByte(MemoryBank.Persistent, secondAddress);

                m_MemoryService.WriteByte(MemoryBank.Persistent, firstAddress,  secondByte);
                m_MemoryService.WriteByte(MemoryBank.Persistent, secondAddress, firstByte);
            }
        }

        void IInventoryStore.Sort(IItemDatabase items, IItemSortOrder order)
        {
            byte[][]         slots       = new byte[m_SlotCount][];
            int[]            groups      = new int[m_SlotCount];
            ItemDefinition[] definitions = new ItemDefinition[m_SlotCount];
            int[]            sorted      = new int[m_SlotCount];

            for (int slot = 0; slot < m_SlotCount; slot++)
            {
                ulong item = ItemIn(slot);

                slots[slot]  = ReadSlot(slot);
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
            for (int i = 1; i < m_SlotCount; i++)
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

            for (int slot = 0; slot < m_SlotCount; slot++)
            {
                WriteSlot(slot, slots[sorted[slot]]);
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

        private void Add(int slot, ulong item, int count)
        {
            if (slot < 0)
            {
                slot = SlotOf(0);

                if (slot < 0)
                {
                    return;
                }

                m_MemoryService.WriteUlong(MemoryBank.Persistent, (ushort)(SlotAt(slot) + m_ItemOffset), item);
            }

            ushort maximum = m_MemoryService.ReadUshort(MemoryBank.Session, m_MaximumAddress);
            long   limit   = maximum == 0 ? ushort.MaxValue : maximum;
            long   wanted  = (long)CountIn(slot) + count;
            long   held    = math.min(wanted, limit);

            WriteCount(slot, (int)held);
        }

        private void TakeAway(int slot, long count)
        {
            long left = CountIn(slot) - count;

            if (left > 0)
            {
                WriteCount(slot, (int)left);
                return;
            }

            WriteCount(slot, 0);
            m_MemoryService.WriteUlong(MemoryBank.Persistent, (ushort)(SlotAt(slot) + m_ItemOffset), 0UL);
        }

        private int SlotOf(ulong item)
        {
            for (int slot = 0; slot < m_SlotCount; slot++)
            {
                if (ItemIn(slot) == item)
                {
                    return slot;
                }
            }

            return -1;
        }

        private byte[] ReadSlot(int slot)
        {
            int    start = SlotAt(slot);
            byte[] bytes = new byte[m_SlotSize];

            for (int i = 0; i < m_SlotSize; i++)
            {
                bytes[i] = m_MemoryService.ReadByte(MemoryBank.Persistent, (ushort)(start + i));
            }

            return bytes;
        }

        private void WriteSlot(int slot, byte[] bytes)
        {
            int start = SlotAt(slot);

            for (int i = 0; i < m_SlotSize; i++)
            {
                m_MemoryService.WriteByte(MemoryBank.Persistent, (ushort)(start + i), bytes[i]);
            }
        }

        private void WriteCount(int slot, int count)
        {
            m_MemoryService.WriteUshort(MemoryBank.Persistent, (ushort)(SlotAt(slot) + m_CountOffset), (ushort)count);
        }

        private ulong ItemIn(int slot) => m_MemoryService.ReadUlong(MemoryBank.Persistent, (ushort)(SlotAt(slot) + m_ItemOffset));

        private int CountIn(int slot) => m_MemoryService.ReadUshort(MemoryBank.Persistent, (ushort)(SlotAt(slot) + m_CountOffset));

        private int SlotAt(int slot) => m_InventoryOffset + slot * m_SlotSize;
    }
}
