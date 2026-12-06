using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>An equipment inventory of three slots, each a piece and a count, at most 99 of a piece in each.</summary>
    internal static class EquipmentInventories
    {
        internal const ulong SWORD = 0x1111;
        internal const ulong MAIL  = 0x2222;
        internal const ulong ROD   = 0x3333;
        internal const ulong CHARM = 0x4444;

        internal const ushort MAXIMUM = 99;

        private const ushort INVENTORY = 0;
        private const ushort LIMIT     = 0;
        private const int    SLOT      = 10;
        private const int    COUNT     = 8;
        private const int    SLOTS     = 3;

        internal static IMemoryService Memory()
        {
            IMemoryService memory = TestMemory.Make(64);

            memory.WriteUshort(MemoryBank.Session, LIMIT, MAXIMUM);

            return memory;
        }

        internal static IEquipmentInventoryStore Store(IMemoryService memory)
        {
            VariableRecordField[] fields =
            {
                new VariableRecordField(CoreVariables.INVENTORY_ITEM, VariableWidth.ULong, 1, 0),
                new VariableRecordField(CoreVariables.INVENTORY_COUNT, VariableWidth.UShort, 1, 0)
            };

            TestVariableMap map = new TestVariableMap().AddRecord(CoreVariables.EQUIPMENT_INVENTORY, MemoryBank.Persistent, INVENTORY, SLOTS, fields)
                                                       .Add(CoreVariables.ITEM_COUNT_MAXIMUM, MemoryBank.Session, VariableWidth.UShort, LIMIT, 0);

            return new EquipmentInventoryStore(memory, map);
        }

        internal static void Put(IMemoryService memory, int slot, ulong piece, ushort count)
        {
            ushort start = (ushort)(INVENTORY + slot * SLOT);

            memory.WriteUlong(MemoryBank.Persistent, start, piece);
            memory.WriteUshort(MemoryBank.Persistent, (ushort)(start + COUNT), count);
        }
    }
}
