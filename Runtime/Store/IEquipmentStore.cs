using System.Collections.Generic;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;

namespace RPGFramework.Core.Store
{
    /// <summary>
    /// What each roster record's character wears, as <see cref="CoreVariables.ROSTER_EQUIPMENT" /> holds it: a piece's
    /// name hash per equipment slot, in the equipment database's order, zero for nothing. Read and written as it is:
    /// nothing is moved to or from the equipment inventory, and nothing worked out again.
    /// </summary>
    public interface IEquipmentStore
    {
        /// <summary>How many equipment slots a record has: the game's count.</summary>
        int SlotCount { get; }

        /// <summary>The piece a roster record's character wears in a slot, as its name's hash; zero for nothing.</summary>
        ulong GetEquipped(int record, int slot);

        /// <summary>Puts a piece in a roster record's slot, zero to empty it.</summary>
        void SetEquipped(int record, int slot, ulong piece);
    }

    /// <summary>
    /// Kept in <see cref="CoreVariables.ROSTER" />'s <see cref="CoreVariables.ROSTER_EQUIPMENT" />, so a save holds it and
    /// a new game starts from the map's defaults.
    /// </summary>
    internal sealed class EquipmentStore : IEquipmentStore
    {
        private const int PIECE_BYTES = sizeof(ulong);

        private readonly IMemoryService m_MemoryService;
        private readonly int            m_RosterOffset;
        private readonly int            m_RecordSize;
        private readonly int            m_EquipmentOffset;
        private readonly int            m_SlotCount;

        public EquipmentStore(IMemoryService memoryService, IVariableMap variableMap)
        {
            variableMap.TryGetVariable(CoreVariables.ROSTER, out VariableDefinition roster);

            m_MemoryService   = memoryService;
            m_RosterOffset    = roster.Offset;
            m_RecordSize      = roster.ElementSize;
            m_EquipmentOffset = roster.GetFieldOffset(CoreVariables.ROSTER_EQUIPMENT);
            m_SlotCount       = SlotsIn(roster);
        }

        int IEquipmentStore.SlotCount => m_SlotCount;

        ulong IEquipmentStore.GetEquipped(int record, int slot) => m_MemoryService.ReadUlong(MemoryBank.Persistent, SlotOf(record, slot));

        void IEquipmentStore.SetEquipped(int record, int slot, ulong piece)
        {
            m_MemoryService.WriteUlong(MemoryBank.Persistent, SlotOf(record, slot), piece);
        }

        private static int SlotsIn(VariableDefinition roster)
        {
            IReadOnlyList<VariableRecordField> fields = roster.Fields;

            for (int i = 0; i < fields.Count; i++)
            {
                if (fields[i].Name == CoreVariables.ROSTER_EQUIPMENT)
                {
                    return fields[i].Count;
                }
            }

            return 0;
        }

        private ushort SlotOf(int record, int slot) => (ushort)(m_RosterOffset + record * m_RecordSize + m_EquipmentOffset + slot * PIECE_BYTES);
    }
}
