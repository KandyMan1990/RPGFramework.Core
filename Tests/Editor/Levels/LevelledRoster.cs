using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Levels
{
    /// <summary>A roster of three records no one wears yet, each with an experience and a level, and room before it in the bank.</summary>
    internal sealed class LevelledRoster
    {
        private const ushort ROSTER = 8;

        private readonly IMemoryService  m_Memory;
        private readonly TestVariableMap m_Map;
        private readonly ILevelStore     m_Store;

        internal LevelledRoster()
        {
            VariableRecordField[] fields =
            {
                new VariableRecordField(CoreVariables.ROSTER_CHARACTER, VariableWidth.ULong, 1, 0),
                new VariableRecordField(CoreVariables.ROSTER_JOINED, VariableWidth.Bool, 1, 0),
                new VariableRecordField(CoreVariables.ROSTER_LOCKED, VariableWidth.Bool, 1, 0),
                new VariableRecordField(CoreVariables.ROSTER_EXPERIENCE, VariableWidth.UInt, 1, 0),
                new VariableRecordField(CoreVariables.ROSTER_LEVEL, VariableWidth.UShort, 1, 1)
            };

            m_Map = new TestVariableMap().Add(CoreVariables.PARTY, MemoryBank.Persistent, VariableWidth.Byte, 0, CoreVariables.EMPTY_PARTY_SLOT, 3)
                                         .AddRecord(CoreVariables.ROSTER, MemoryBank.Persistent, ROSTER, 3, fields)
                                         .AddParties(56, 1, 3);

            m_Memory = TestMemory.Make(64);
            m_Store  = new LevelStore(m_Memory, m_Map);
        }

        internal ILevelStore Store => m_Store;

        /// <summary>Puts a record at a level with some experience.</summary>
        internal void Put(int record, int level, uint experience)
        {
            m_Store.SetLevel(record, level);
            m_Store.SetExperience(record, experience);
        }

        /// <summary>The roster as a party reads it, its records worn by these characters in order.</summary>
        internal IPartyStore WornBy(params ulong[] characters)
        {
            VariableDefinition roster = Roster();

            for (int i = 0; i < characters.Length; i++)
            {
                m_Memory.WriteUlong(MemoryBank.Persistent, (ushort)roster.GetElementOffset(i), characters[i]);
            }

            return new PartyStore(m_Memory, m_Map);
        }

        private VariableDefinition Roster()
        {
            IVariableMap map = m_Map;

            map.TryGetVariable(CoreVariables.ROSTER, out VariableDefinition roster);

            return roster;
        }
    }
}
