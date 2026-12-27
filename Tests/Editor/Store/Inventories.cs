using RPGFramework.Core.Databases;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>
    /// An inventory of six slots, each an item, a count and a game's own Age, and the most of one item a slot holds; and
    /// a database of two kinds, Recovery and then Key, listing a Potion and a Key, then an Ether and a Tent of Recovery.
    /// Lost is an item it does not have.
    /// </summary>
    internal static class Inventories
    {
        internal const ulong POTION = 0x1111;
        internal const ulong KEY    = 0x2222;
        internal const ulong ETHER  = 0x3333;
        internal const ulong TENT   = 0x4444;
        internal const ulong LOST   = 0x5555;

        internal const int SLOTS = 6;

        private const string AGE = "Age";

        private const ulong RECOVERY_KIND = 0xAAAA;
        private const ulong KEY_KIND      = 0xBBBB;

        private const ushort INVENTORY = 0;
        private const ushort MAXIMUM   = 0;
        private const int    SLOT      = 11;

        internal static IMemoryService Memory(ushort maximum)
        {
            IMemoryService memory = TestMemory.Make(128);

            memory.WriteUshort(MemoryBank.Session, MAXIMUM, maximum);

            return memory;
        }

        internal static IInventoryStore Store(IMemoryService memory)
        {
            VariableRecordField[] fields =
            {
                new VariableRecordField(CoreVariables.INVENTORY_ITEM, VariableWidth.ULong, 1, 0),
                new VariableRecordField(CoreVariables.INVENTORY_COUNT, VariableWidth.UShort, 1, 0),
                new VariableRecordField(AGE, VariableWidth.Byte, 1, 0)
            };

            TestVariableMap map = new TestVariableMap().AddRecord(CoreVariables.INVENTORY, MemoryBank.Persistent, INVENTORY, SLOTS, fields)
                                                       .Add(CoreVariables.ITEM_COUNT_MAXIMUM, MemoryBank.Session, VariableWidth.UShort, MAXIMUM, 0);

            return new InventoryStore(memory, map);
        }

        internal static void Put(IMemoryService memory, int slot, ulong item, ushort count, byte age)
        {
            ushort start = (ushort)(INVENTORY + slot * SLOT);

            memory.WriteUlong(MemoryBank.Persistent, start, item);
            memory.WriteUshort(MemoryBank.Persistent, (ushort)(start + 8), count);
            memory.WriteByte(MemoryBank.Persistent, (ushort)(start + 10), age);
        }

        internal static byte AgeIn(IMemoryService memory, int slot)
        {
            ushort age = (ushort)(INVENTORY + slot * SLOT + 10);

            return memory.ReadByte(MemoryBank.Persistent, age);
        }

        internal static IItemDatabase Database()
        {
            ItemDefinition[] items =
            {
                new ItemDefinition(POTION, 0, 0, 0, 0, 0, RECOVERY_KIND, 0, 0, true, true, 0, ItemTarget.None, false, 0, 0, 0, 0),
                new ItemDefinition(KEY, 0, 0, 0, 0, 0, KEY_KIND, 0, 0, false, false, 0, ItemTarget.None, false, 0, 0, 1, 1),
                new ItemDefinition(ETHER, 0, 0, 0, 0, 0, RECOVERY_KIND, 0, 0, true, true, 0, ItemTarget.None, false, 0, 0, 2, 0),
                new ItemDefinition(TENT, 0, 0, 0, 0, 0, RECOVERY_KIND, 0, 0, true, false, 0, ItemTarget.None, false, 0, 0, 3, 0)
            };

            return new FakeItemDatabase(items);
        }

        /// <summary>The items in the slots, in order.</summary>
        internal static ulong[] Items(IInventoryStore store)
        {
            ulong[] items = new ulong[store.SlotCount];

            for (int slot = 0; slot < items.Length; slot++)
            {
                items[slot] = store.GetSlotItem(slot);
            }

            return items;
        }
    }
}
