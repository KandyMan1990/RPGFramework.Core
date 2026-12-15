using System;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>Two records of chosen names, each a character and nine bytes, and the playthrough previewed as a menu reads it.</summary>
    internal sealed class ChosenNames
    {
        internal const ulong HERO  = 0x1111;
        internal const ulong PET   = 0x2222;
        internal const ulong RIVAL = 0x3333;

        internal const int NAME_BYTES = 9;

        private const int RECORDS = 2;
        private const int OFFSET  = 5;

        private readonly TestVariableMap  m_Map;
        private readonly MemoryService    m_Memory;
        private readonly IChosenNameStore m_Store;

        internal ChosenNames()
        {
            m_Map    = MapOf(NAME_BYTES);
            m_Memory = TestMemory.Make(64);
            m_Store  = new ChosenNameStore(m_Memory, m_Map);
        }

        internal IChosenNameStore Store => m_Store;

        internal string Read(ulong character)
        {
            IMemoryBankAccess banks   = m_Memory;
            byte[]            bank    = banks.Copy(MemoryBank.Persistent);
            SavePreview       preview = new SavePreview("save000.sav", DateTime.MinValue, bank, m_Map, SaveState.Loadable);

            return preview.ReadChosenName(character);
        }

        /// <summary>The map, its names holding <paramref name="nameBytes" /> each.</summary>
        internal static TestVariableMap MapOf(int nameBytes)
        {
            VariableRecordField[] fields =
            {
                new VariableRecordField(CoreVariables.CHOSEN_NAME_CHARACTER, VariableWidth.ULong, 1,         0),
                new VariableRecordField(CoreVariables.CHOSEN_NAME,           VariableWidth.Byte,  nameBytes, 0)
            };

            return new TestVariableMap().AddRecord(CoreVariables.CHOSEN_NAMES, MemoryBank.Persistent, OFFSET, RECORDS, fields);
        }
    }
}
