using System;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Equipment;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Saves;

namespace RPGFramework.Core.Tests.Equipment
{
    /// <summary>
    /// A Hero in roster record 0 and a Mage in record 1, each wearing a Weapon, which takes swords and must hold one, and
    /// a Body, which takes mail and may be emptied; the Hero a Bronze sword and Leather. The equipment inventory's four
    /// slots hold an Iron sword, two Chain mails and a Staff only the Mage may wear, the last slot empty or, full, a
    /// Copper sword. Neither has joined until a test says so. A game's own <c>Power</c> field beside each member's equipment, which the provider keeps.
    /// </summary>
    internal sealed class EquipmentGame
    {
        internal const ulong HERO = 0xAA01;
        internal const ulong MAGE = 0xAA02;

        internal const ulong SWORD = 0xBB01;
        internal const ulong MAIL  = 0xBB02;

        internal const ulong WEAPON_SLOT_NAME = 0xCC01;
        internal const ulong BODY_SLOT_NAME   = 0xCC02;

        internal const ulong BRONZE  = 0xDD01;
        internal const ulong IRON    = 0xDD02;
        internal const ulong COPPER  = 0xDD03;
        internal const ulong STAFF   = 0xDD04;
        internal const ulong LEATHER = 0xDD05;
        internal const ulong CHAIN   = 0xDD06;

        internal const int WEAPON = 0;
        internal const int BODY   = 1;

        internal const int HERO_RECORD = 0;
        internal const int MAGE_RECORD = 1;

        internal const string POWER = "Power";

        private const ushort PARTY     = 0;
        private const ushort ROSTER    = 8;
        private const int    RECORD    = 27;
        private const int    JOINED_AT = 8;
        private const int    POWER_AT  = 25;
        private const ushort INVENTORY = 64;
        private const int    SLOT      = 10;
        private const int    SLOTS     = 4;
        private const ushort MAXIMUM   = 0;
        private const int    PARTIES   = 104;

        private readonly IMemoryService           m_Memory;
        private readonly IMemoryBankAccess        m_Banks;
        private readonly IEquipmentStore          m_Equipment;
        private readonly IEquipmentInventoryStore m_Inventory;
        private readonly FakeEquipmentProvider    m_Provider;
        private readonly IEquipService            m_Service;
        private readonly IEquipmentOptimiser      m_Optimiser;
        private readonly IEquipmentDatabase       m_Database;

        internal EquipmentGame(bool full)
        {
            VariableRecordField[] roster =
            {
                new VariableRecordField(CoreVariables.ROSTER_CHARACTER, VariableWidth.ULong, 1, 0),
                new VariableRecordField(CoreVariables.ROSTER_JOINED, VariableWidth.Bool, 1, 0),
                new VariableRecordField(CoreVariables.ROSTER_EQUIPMENT, VariableWidth.ULong, 2, 0),
                new VariableRecordField(POWER, VariableWidth.UShort, 1, 0)
            };

            VariableRecordField[] inventory =
            {
                new VariableRecordField(CoreVariables.INVENTORY_ITEM, VariableWidth.ULong, 1, 0),
                new VariableRecordField(CoreVariables.INVENTORY_COUNT, VariableWidth.UShort, 1, 0)
            };

            TestVariableMap map = new TestVariableMap().Add(CoreVariables.PARTY, MemoryBank.Persistent, VariableWidth.Byte, PARTY, 255, 3)
                                                       .AddRecord(CoreVariables.ROSTER, MemoryBank.Persistent, ROSTER, 2, roster)
                                                       .AddRecord(CoreVariables.EQUIPMENT_INVENTORY, MemoryBank.Persistent, INVENTORY, SLOTS, inventory)
                                                       .Add(CoreVariables.ITEM_COUNT_MAXIMUM, MemoryBank.Session, VariableWidth.UShort, MAXIMUM, 0)
                                                       .AddParties(PARTIES, 1, 3);

            MemoryService memory = TestMemory.Make(128);

            m_Memory    = memory;
            m_Banks     = memory;
            m_Equipment = new EquipmentStore(memory, map);
            m_Inventory = new EquipmentInventoryStore(memory, map);
            m_Provider  = new FakeEquipmentProvider(memory, m_Equipment);
            m_Database  = CreateDatabase();

            IPartyStore      party = new PartyStore(memory, map);
            ISaveDataService saves = new SaveDataService(memory, memory, map, new FakeSaveStorage(), null);

            m_Service   = new EquipService(m_Equipment, m_Inventory, party, m_Provider, saves, memory);
            m_Optimiser = new EquipmentOptimiser(m_Service, m_Equipment, m_Inventory, m_Provider, memory);

            m_Memory.WriteUshort(MemoryBank.Session, MAXIMUM, 99);
            m_Memory.WriteUlong(MemoryBank.Persistent, ROSTER, HERO);
            m_Memory.WriteUlong(MemoryBank.Persistent, ROSTER + RECORD, MAGE);

            m_Equipment.SetEquipped(HERO_RECORD, WEAPON, BRONZE);
            m_Equipment.SetEquipped(HERO_RECORD, BODY, LEATHER);

            Put(0, IRON, 1);
            Put(1, CHAIN, 2);
            Put(2, STAFF, 1);

            if (full)
            {
                Put(3, COPPER, 1);
            }

            ((IEquipmentProvider)m_Provider).Refresh(HERO_RECORD);
            m_Provider.ClearCalls();
        }

        internal IMemoryBankAccess Banks => m_Banks;

        internal IEquipmentStore Equipment => m_Equipment;

        internal IEquipmentInventoryStore Inventory => m_Inventory;

        internal FakeEquipmentProvider Provider => m_Provider;

        internal IEquipService Service => m_Service;

        internal IEquipmentOptimiser Optimiser => m_Optimiser;

        internal IEquipmentDatabase Database => m_Database;

        /// <summary>The Hero's <c>Power</c>, as the provider last kept it.</summary>
        internal int HeroPower => FakeEquipmentProvider.ReadPower(m_Memory, HERO_RECORD);

        internal void Join(int record)
        {
            m_Memory.WriteBool(MemoryBank.Persistent, (ushort)(ROSTER + record * RECORD + JOINED_AT), true);
        }

        internal static ushort PowerAt(int record) => (ushort)(ROSTER + record * RECORD + POWER_AT);

        private static IEquipmentDatabase CreateDatabase()
        {
            EquipSlotDefinition[] slots =
            {
                new EquipSlotDefinition(WEAPON_SLOT_NAME, 0, new[] { SWORD }, false, 0),
                new EquipSlotDefinition(BODY_SLOT_NAME, 0, new[] { MAIL }, true, 0)
            };

            EquipmentDefinition[] pieces =
            {
                new EquipmentDefinition(BRONZE, 0, 0, SWORD, 0, 0, new[] { HERO }),
                new EquipmentDefinition(IRON, 0, 0, SWORD, 0, 0, Array.Empty<ulong>()),
                new EquipmentDefinition(COPPER, 0, 0, SWORD, 0, 0, Array.Empty<ulong>()),
                new EquipmentDefinition(STAFF, 0, 0, SWORD, 0, 0, new[] { MAGE }),
                new EquipmentDefinition(LEATHER, 0, 0, MAIL, 0, 0, Array.Empty<ulong>()),
                new EquipmentDefinition(CHAIN, 0, 0, MAIL, 0, 0, Array.Empty<ulong>())
            };

            return new FakeEquipmentDatabase(slots, pieces);
        }

        private void Put(int slot, ulong piece, ushort count)
        {
            ushort start = (ushort)(INVENTORY + slot * SLOT);

            m_Memory.WriteUlong(MemoryBank.Persistent, start, piece);
            m_Memory.WriteUshort(MemoryBank.Persistent, (ushort)(start + 8), count);
        }
    }
}
