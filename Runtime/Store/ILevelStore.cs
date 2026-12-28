using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;

namespace RPGFramework.Core.Store
{
    /// <summary>
    /// Each roster record's experience and level, as they are kept. <see cref="Levels.IExperienceService" /> gives
    /// experience and raises the level it earns; writing here raises nothing. Core binds one over the roster's fields.
    /// </summary>
    public interface ILevelStore
    {
        /// <summary>All the experience a roster record's character has been given.</summary>
        uint GetExperience(int record);

        /// <summary>The level a roster record's character is at.</summary>
        int GetLevel(int record);

        /// <summary>Sets a roster record's experience, their level left as it is.</summary>
        void SetExperience(int record, uint experience);

        /// <summary>Sets a roster record's level, their experience left as it is.</summary>
        void SetLevel(int record, int level);
    }

    /// <summary>
    /// Kept in <see cref="CoreVariables.ROSTER" />'s <see cref="CoreVariables.ROSTER_EXPERIENCE" /> and
    /// <see cref="CoreVariables.ROSTER_LEVEL" />, so a save holds them and a new game starts from the map's defaults.
    /// </summary>
    internal sealed class LevelStore : ILevelStore
    {
        private readonly IMemoryService m_MemoryService;
        private readonly int            m_RosterOffset;
        private readonly int            m_RecordSize;
        private readonly int            m_ExperienceOffset;
        private readonly int            m_LevelOffset;

        public LevelStore(IMemoryService memoryService, IVariableMap variableMap)
        {
            variableMap.TryGetVariable(CoreVariables.ROSTER, out VariableDefinition roster);

            m_MemoryService    = memoryService;
            m_RosterOffset     = roster.Offset;
            m_RecordSize       = roster.ElementSize;
            m_ExperienceOffset = roster.GetFieldOffset(CoreVariables.ROSTER_EXPERIENCE);
            m_LevelOffset      = roster.GetFieldOffset(CoreVariables.ROSTER_LEVEL);
        }

        uint ILevelStore.GetExperience(int record) => m_MemoryService.ReadUint(MemoryBank.Persistent, FieldOf(record, m_ExperienceOffset));

        int ILevelStore.GetLevel(int record) => m_MemoryService.ReadUshort(MemoryBank.Persistent, FieldOf(record, m_LevelOffset));

        void ILevelStore.SetExperience(int record, uint experience)
        {
            m_MemoryService.WriteUint(MemoryBank.Persistent, FieldOf(record, m_ExperienceOffset), experience);
        }

        void ILevelStore.SetLevel(int record, int level)
        {
            m_MemoryService.WriteUshort(MemoryBank.Persistent, FieldOf(record, m_LevelOffset), (ushort)level);
        }

        private ushort FieldOf(int record, int fieldOffset) => (ushort)(m_RosterOffset + record * m_RecordSize + fieldOffset);
    }
}
