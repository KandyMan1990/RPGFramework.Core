using RPGFramework.Core.Databases;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
#if UNITY_EDITOR
using UnityEngine;
#endif

namespace RPGFramework.Core.Store
{
    /// <summary>
    /// Which statuses each roster record's character has, kept through a battle and a save: poisoned, silenced. Being
    /// knocked out is not one of them, but 0 HP in the <see cref="IHitPointStore" />. Core binds it.
    /// </summary>
    public interface IStatusStore
    {
        /// <summary>Whether a roster record's character has a status, by its name's hash; false for one the game does not have.</summary>
        bool HasStatus(int record, ulong status);

        /// <summary>Whether a roster record's character has any status at all.</summary>
        bool HasAnyStatus(int record);

        /// <summary>Gives a roster record's character a status, or takes it from them; one the game does not have changes nothing.</summary>
        void SetStatus(int record, ulong status, bool on);

        /// <summary>Takes every status from a roster record's character.</summary>
        void ClearStatuses(int record);
    }

    /// <summary>
    /// Kept in <see cref="CoreVariables.ROSTER" />'s <see cref="CoreVariables.ROSTER_STATUSES" />, a status's name hash in
    /// each slot, so a save holds them and a new game starts from the map's defaults. A slot naming a status the database no
    /// longer has, as an old save's may, counts as empty.
    /// </summary>
    internal sealed class StatusStore : IStatusStore
    {
        private const int STATUS_BYTES = sizeof(ulong);

        private readonly IMemoryService  m_MemoryService;
        private readonly IStatusDatabase m_Statuses;
        private readonly int             m_RosterOffset;
        private readonly int             m_RecordSize;
        private readonly int             m_StatusesOffset;
        private readonly int             m_SlotCount;

        public StatusStore(IMemoryService memoryService, IVariableMap variableMap, IStatusDatabase statuses)
        {
            variableMap.TryGetVariable(CoreVariables.ROSTER, out VariableDefinition roster);

            m_MemoryService  = memoryService;
            m_Statuses       = statuses;
            m_RosterOffset   = roster.Offset;
            m_RecordSize     = roster.ElementSize;
            m_StatusesOffset = roster.GetFieldOffset(CoreVariables.ROSTER_STATUSES);
            m_SlotCount      = roster.GetFieldCount(CoreVariables.ROSTER_STATUSES);
        }

        bool IStatusStore.HasStatus(int record, ulong status) => IsKnown(status) && SlotHolding(record, status) >= 0;

        bool IStatusStore.HasAnyStatus(int record)
        {
            for (int slot = 0; slot < m_SlotCount; slot++)
            {
                if (IsKnown(Read(record, slot)))
                {
                    return true;
                }
            }

            return false;
        }

        void IStatusStore.SetStatus(int record, ulong status, bool on)
        {
            if (!IsKnown(status))
            {
#if UNITY_EDITOR
                Debug.LogWarning($"No status {status:X16} in the statuses' file, so no one was given it or cured of it: export the Status Database if it has one");
#endif
                return;
            }

            int slot = SlotHolding(record, status);

            if (on && slot < 0)
            {
                Write(record, FreeSlot(record), status);
            }
            else if (!on && slot >= 0)
            {
                Write(record, slot, 0);
            }
        }

        void IStatusStore.ClearStatuses(int record)
        {
            for (int slot = 0; slot < m_SlotCount; slot++)
            {
                Write(record, slot, 0);
            }
        }

        private int SlotHolding(int record, ulong status)
        {
            for (int slot = 0; slot < m_SlotCount; slot++)
            {
                if (Read(record, slot) == status)
                {
                    return slot;
                }
            }

            return -1;
        }

        // There is always one: the export refuses more statuses that outlast a battle than a member has slots.
        private int FreeSlot(int record)
        {
            int slot = 0;

            while (slot < m_SlotCount - 1 && IsKnown(Read(record, slot)))
            {
                slot++;
            }

            return slot;
        }

        private bool IsKnown(ulong status) => m_Statuses.TryGetDefinition(status, out StatusDefinition _);

        private ulong Read(int record, int slot) => m_MemoryService.ReadUlong(MemoryBank.Persistent, SlotOf(record, slot));

        private void Write(int record, int slot, ulong status)
        {
            m_MemoryService.WriteUlong(MemoryBank.Persistent, SlotOf(record, slot), status);
        }

        private ushort SlotOf(int record, int slot) => (ushort)(m_RosterOffset + record * m_RecordSize + m_StatusesOffset + slot * STATUS_BYTES);
    }
}
