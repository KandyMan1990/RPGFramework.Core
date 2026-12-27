using System;
using System.Threading.Tasks;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Shops;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Equipment;
using RPGFramework.Core.Tests.Store;

namespace RPGFramework.Core.Tests.Shops
{
    /// <summary>
    /// A party with 1,000 money of at most 9,999, at most 99 of one thing, and three empty slots each for its items and
    /// its equipment, in front of a shop. A Potion costs 100 and sells for 40, a Key has neither price, and a Sword costs
    /// 300 and sells for 75. A game's own goods and prices are given.
    /// </summary>
    internal sealed class ShopGame
    {
        internal const ulong SHOP = 0x5401;

        internal const ulong POTION = 0x1111;
        internal const ulong KEY    = 0x2222;
        internal const ulong SWORD  = 0x3333;

        internal const uint MONEY         = 1000;
        internal const uint MONEY_MAXIMUM = 9999;

        internal const uint POTION_PRICE      = 100;
        internal const uint POTION_SELL_PRICE = 40;
        internal const uint SWORD_PRICE       = 300;
        internal const uint SWORD_SELL_PRICE  = 75;

        internal const int COUNT_MAXIMUM = 99;

        private const ushort MONEY_AT         = 0;
        private const ushort ITEMS_AT         = 8;
        private const ushort EQUIPMENT_AT     = 40;
        private const ushort MONEY_MAXIMUM_AT = 0;
        private const ushort COUNT_MAXIMUM_AT = 4;
        private const int    SLOTS            = 3;

        private readonly IMoneyStore              m_Money;
        private readonly IInventoryStore          m_Items;
        private readonly IEquipmentInventoryStore m_Equipment;
        private readonly FakeItemDatabase         m_ItemDatabase;
        private readonly IShopService             m_Service;
        private readonly ItemDefinition           m_Potion;
        private readonly ItemDefinition           m_Key;
        private readonly EquipmentDefinition      m_Sword;

        internal ShopGame()
            : this(new NullGoodsProviderDatabase(), new NullShopProvider())
        {
        }

        internal ShopGame(IGoodsProviderDatabase goods, IShopProvider prices)
        {
            VariableRecordField[] slot =
            {
                new VariableRecordField(CoreVariables.INVENTORY_ITEM, VariableWidth.ULong, 1, 0),
                new VariableRecordField(CoreVariables.INVENTORY_COUNT, VariableWidth.UShort, 1, 0)
            };

            TestVariableMap map = new TestVariableMap().Add(CoreVariables.MONEY, MemoryBank.Persistent, VariableWidth.UInt, MONEY_AT, 0)
                                                       .Add(CoreVariables.MONEY_MAXIMUM, MemoryBank.Session, VariableWidth.UInt, MONEY_MAXIMUM_AT, 0)
                                                       .Add(CoreVariables.ITEM_COUNT_MAXIMUM, MemoryBank.Session, VariableWidth.UShort, COUNT_MAXIMUM_AT, 0)
                                                       .AddRecord(CoreVariables.INVENTORY, MemoryBank.Persistent, ITEMS_AT, SLOTS, slot)
                                                       .AddRecord(CoreVariables.EQUIPMENT_INVENTORY, MemoryBank.Persistent, EQUIPMENT_AT, SLOTS, slot);

            IMemoryService memory = TestMemory.Make(80);

            memory.WriteUint(MemoryBank.Persistent, MONEY_AT, MONEY);
            memory.WriteUint(MemoryBank.Session, MONEY_MAXIMUM_AT, MONEY_MAXIMUM);
            memory.WriteUshort(MemoryBank.Session, COUNT_MAXIMUM_AT, COUNT_MAXIMUM);

            m_Money     = new MoneyStore(memory, map);
            m_Items     = new InventoryStore(memory, map);
            m_Equipment = new EquipmentInventoryStore(memory, map);

            m_Potion = new ItemDefinition(POTION, 0, 0, 0, 0, 0, 0, POTION_PRICE, POTION_SELL_PRICE, true, true, 0, ItemTarget.None, false, 0, 0, 0, 0);
            m_Key    = new ItemDefinition(KEY, 0, 0, 0, 0, 0, 0, 0, 0, false, false, 0, ItemTarget.None, false, 0, 0, 1, 0);
            m_Sword  = new EquipmentDefinition(SWORD, 0, 0, 0, SWORD_PRICE, SWORD_SELL_PRICE, Array.Empty<ulong>());

            m_ItemDatabase = new FakeItemDatabase(new[] { m_Potion, m_Key });

            FakeEquipmentDatabase equipmentDatabase = new FakeEquipmentDatabase(Array.Empty<EquipSlotDefinition>(), new[] { m_Sword });

            m_Service = new ShopService(new ItemLoader(m_ItemDatabase), m_Items, new EquipmentLoader(equipmentDatabase), m_Equipment, goods, prices, m_Money);
        }

        internal IMoneyStore Money => m_Money;

        internal IInventoryStore Items => m_Items;

        internal IEquipmentInventoryStore Equipment => m_Equipment;

        internal FakeItemDatabase ItemDatabase => m_ItemDatabase;

        internal IShopService Service => m_Service;

        internal IGoodsDefinition Potion => m_Potion;

        internal IGoodsDefinition Key => m_Key;

        internal IGoodsDefinition Sword => m_Sword;

        private sealed class ItemLoader : IItemDatabaseLoader
        {
            private readonly IItemDatabase m_Database;

            internal ItemLoader(IItemDatabase database)
            {
                m_Database = database;
            }

            Task<IItemDatabase> IItemDatabaseLoader.LoadAsync() => Task.FromResult(m_Database);
        }

        private sealed class EquipmentLoader : IEquipmentDatabaseLoader
        {
            private readonly IEquipmentDatabase m_Database;

            internal EquipmentLoader(IEquipmentDatabase database)
            {
                m_Database = database;
            }

            Task<IEquipmentDatabase> IEquipmentDatabaseLoader.LoadAsync() => Task.FromResult(m_Database);
        }
    }
}
