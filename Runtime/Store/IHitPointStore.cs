using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;

namespace RPGFramework.Core.Store
{
    /// <summary>
    /// Each roster record's HP and its maximum, which Core's item effects, the menus and the battle read. A member at 0 HP
    /// is knocked out. Core binds one over the roster's fields; a game whose maximum is worked out as it is asked, rather
    /// than kept in <see cref="CoreVariables.ROSTER_MAX_HP" />, binds its own.
    /// </summary>
    public interface IHitPointStore
    {
        /// <summary>A roster record's HP now; 0 when they are knocked out.</summary>
        int GetHitPoints(int record);

        /// <summary>The most HP a roster record's character can have.</summary>
        int GetMaxHitPoints(int record);

        /// <summary>Sets a roster record's HP; 0 knocks them out.</summary>
        void SetHitPoints(int record, int hitPoints);
    }

    /// <summary>
    /// Kept in <see cref="CoreVariables.ROSTER" />'s <see cref="CoreVariables.ROSTER_HP" /> and
    /// <see cref="CoreVariables.ROSTER_MAX_HP" />, so a save holds them and a new game starts from the map's defaults.
    /// </summary>
    internal sealed class HitPointStore : IHitPointStore
    {
        private readonly IMemoryService m_MemoryService;
        private readonly int            m_RosterOffset;
        private readonly int            m_RecordSize;
        private readonly int            m_HitPointsOffset;
        private readonly int            m_MaxHitPointsOffset;

        public HitPointStore(IMemoryService memoryService, IVariableMap variableMap)
        {
            variableMap.TryGetVariable(CoreVariables.ROSTER, out VariableDefinition roster);

            m_MemoryService      = memoryService;
            m_RosterOffset       = roster.Offset;
            m_RecordSize         = roster.ElementSize;
            m_HitPointsOffset    = roster.GetFieldOffset(CoreVariables.ROSTER_HP);
            m_MaxHitPointsOffset = roster.GetFieldOffset(CoreVariables.ROSTER_MAX_HP);
        }

        int IHitPointStore.GetHitPoints(int record) => (int)m_MemoryService.ReadUint(MemoryBank.Persistent, FieldOf(record, m_HitPointsOffset));

        int IHitPointStore.GetMaxHitPoints(int record) => (int)m_MemoryService.ReadUint(MemoryBank.Persistent, FieldOf(record, m_MaxHitPointsOffset));

        void IHitPointStore.SetHitPoints(int record, int hitPoints)
        {
            m_MemoryService.WriteUint(MemoryBank.Persistent, FieldOf(record, m_HitPointsOffset), (uint)hitPoints);
        }

        private ushort FieldOf(int record, int fieldOffset) => (ushort)(m_RosterOffset + record * m_RecordSize + fieldOffset);
    }
}
