using System;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Statuses
{
    /// <summary>A roster of eight records, each a character and three slots for statuses, with room before it in the bank.</summary>
    internal sealed class StatusRoster
    {
        internal const int SLOTS = 3;

        private const ushort ROSTER    = 8;
        private const int    RECORDS   = 8;
        private const int    CHARACTER = sizeof(ulong);
        private const int    RECORD    = CHARACTER + SLOTS * sizeof(ulong);

        private readonly MemoryService  m_Service;
        private readonly IMemoryService m_Memory;
        private readonly IVariableMap   m_Map;

        internal StatusRoster()
        {
            VariableRecordField[] fields =
            {
                new VariableRecordField(CoreVariables.ROSTER_CHARACTER, VariableWidth.ULong, 1, 0),
                new VariableRecordField(CoreVariables.ROSTER_STATUSES, VariableWidth.ULong, SLOTS, 0)
            };

            m_Map     = new TestVariableMap().AddRecord(CoreVariables.ROSTER, MemoryBank.Persistent, ROSTER, RECORDS, fields);
            m_Service = TestMemory.Make(ROSTER + RECORDS * RECORD);
            m_Memory  = m_Service;
        }

        internal IStatusStore Store(IStatusDatabase statuses) => new StatusStore(m_Memory, m_Map, statuses);

        /// <summary>The roster as a menu reads it, from the playthrough or a save.</summary>
        internal SavePreview Preview()
        {
            IMemoryBankAccess banks = m_Service;
            byte[]            bank  = banks.Copy(MemoryBank.Persistent);

            return new SavePreview("save000.sav", DateTime.MinValue, bank, m_Map, SaveState.Loadable);
        }

        /// <summary>What a record's slots hold as they are in the bank, a status's hash each.</summary>
        internal ulong[] Slots(int record)
        {
            ulong[] slots = new ulong[SLOTS];

            for (int slot = 0; slot < SLOTS; slot++)
            {
                slots[slot] = m_Memory.ReadUlong(MemoryBank.Persistent, SlotOf(record, slot));
            }

            return slots;
        }

        internal void Put(int record, int slot, ulong status)
        {
            m_Memory.WriteUlong(MemoryBank.Persistent, SlotOf(record, slot), status);
        }

        private static ushort SlotOf(int record, int slot) => (ushort)(ROSTER + record * RECORD + CHARACTER + slot * sizeof(ulong));
    }
}
