using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using Unity.Mathematics;

namespace RPGFramework.Core.Store
{
    /// <summary>
    /// An inventory record's slots, each an item's name hash and how many, zero for an empty slot, an item kept to one
    /// slot and limited by the default of <see cref="CoreVariables.ITEM_COUNT_MAXIMUM" />: the items' and the equipment's.
    /// </summary>
    internal sealed class InventorySlots
    {
        private readonly IMemoryService m_MemoryService;
        private readonly int            m_InventoryOffset;
        private readonly int            m_SlotCount;
        private readonly int            m_SlotSize;
        private readonly int            m_ItemOffset;
        private readonly int            m_CountOffset;
        private readonly ushort         m_MaximumAddress;

        internal InventorySlots(IMemoryService memoryService, IVariableMap variableMap, string inventoryName)
        {
            variableMap.TryGetVariable(inventoryName,                    out VariableDefinition inventory);
            variableMap.TryGetVariable(CoreVariables.ITEM_COUNT_MAXIMUM, out VariableDefinition maximum);

            m_MemoryService   = memoryService;
            m_InventoryOffset = inventory.Offset;
            m_SlotCount       = inventory.Count;
            m_SlotSize        = inventory.ElementSize;
            m_ItemOffset      = inventory.GetFieldOffset(CoreVariables.INVENTORY_ITEM);
            m_CountOffset     = inventory.GetFieldOffset(CoreVariables.INVENTORY_COUNT);
            m_MaximumAddress  = (ushort)maximum.Offset;
        }

        internal int SlotCount => m_SlotCount;

        internal ulong ItemIn(int slot) => m_MemoryService.ReadUlong(MemoryBank.Persistent, (ushort)(SlotAt(slot) + m_ItemOffset));

        internal int CountIn(int slot) => m_MemoryService.ReadUshort(MemoryBank.Persistent, (ushort)(SlotAt(slot) + m_CountOffset));

        internal int CountOf(ulong item)
        {
            int slot = SlotOf(item);

            return slot < 0 ? 0 : CountIn(slot);
        }

        internal void Add(ulong item, int count)
        {
            int slot = SlotOf(item);

            if (count > 0)
            {
                Put(slot, item, count);
            }
            else if (count < 0 && slot >= 0)
            {
                TakeAway(slot, -(long)count);
            }
        }

        internal int RoomFor(ulong item)
        {
            int slot = SlotOf(item);

            if (slot >= 0)
            {
                return math.max(0, Limit() - CountIn(slot));
            }

            return SlotOf(0) < 0 ? 0 : Limit();
        }

        internal void Swap(int first, int second)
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

        internal byte[] ReadSlot(int slot)
        {
            int    start = SlotAt(slot);
            byte[] bytes = new byte[m_SlotSize];

            for (int i = 0; i < m_SlotSize; i++)
            {
                bytes[i] = m_MemoryService.ReadByte(MemoryBank.Persistent, (ushort)(start + i));
            }

            return bytes;
        }

        internal void WriteSlot(int slot, byte[] bytes)
        {
            int start = SlotAt(slot);

            for (int i = 0; i < m_SlotSize; i++)
            {
                m_MemoryService.WriteByte(MemoryBank.Persistent, (ushort)(start + i), bytes[i]);
            }
        }

        private void Put(int slot, ulong item, int count)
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

            long wanted = (long)CountIn(slot) + count;
            long held   = math.min(wanted, Limit());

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

        private int Limit()
        {
            ushort maximum = m_MemoryService.ReadUshort(MemoryBank.Session, m_MaximumAddress);

            return maximum == 0 ? ushort.MaxValue : maximum;
        }

        private void WriteCount(int slot, int count)
        {
            m_MemoryService.WriteUshort(MemoryBank.Persistent, (ushort)(SlotAt(slot) + m_CountOffset), (ushort)count);
        }

        private int SlotAt(int slot) => m_InventoryOffset + slot * m_SlotSize;
    }
}
