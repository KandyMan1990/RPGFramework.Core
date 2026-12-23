#if UNITY_EDITOR
using System;
#endif
using System.Text;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;

namespace RPGFramework.Core.Store
{
    /// <summary>
    /// The names the player chose, each kept for a character given as the hash of the name the Character Database knows
    /// them by, in the party or not. A menu reads them from the save it shows, through
    /// <see cref="SaveData.SavePreview.ReadChosenName" />.
    /// </summary>
    public interface IChosenNameStore
    {
        /// <summary>The most bytes a name can take as UTF-8 text: the game's, as its variable map has it.</summary>
        int MaximumBytes { get; }

        /// <summary>The name the player chose for a character; false, and null, when they go by their own key.</summary>
        bool TryGetName(ulong character, out string name);

        /// <summary>
        /// Keeps a name for a character in place of any they had. One past <see cref="MaximumBytes" /> is cut short, so
        /// check it first. With every record taken by another character nothing is kept.
        /// </summary>
        void SetName(ulong character, string name);

        /// <summary>Forgets a character's chosen name, so they go by their own key.</summary>
        void ClearName(ulong character);
    }

    /// <summary>Kept in <see cref="CoreVariables.CHOSEN_NAMES" />, so a save holds them and a new game starts with none.</summary>
    internal sealed class ChosenNameStore : IChosenNameStore
    {
        private readonly IMemoryService m_MemoryService;
        private readonly int            m_Offset;
        private readonly int            m_Count;
        private readonly int            m_RecordSize;
        private readonly int            m_CharacterOffset;
        private readonly int            m_NameOffset;
        private readonly int            m_MaximumBytes;

        public ChosenNameStore(IMemoryService memoryService, IVariableMap variableMap)
        {
            variableMap.TryGetVariable(CoreVariables.CHOSEN_NAMES, out VariableDefinition names);

            m_MemoryService   = memoryService;
            m_Offset          = names.Offset;
            m_Count           = names.Count;
            m_RecordSize      = names.ElementSize;
            m_CharacterOffset = names.GetFieldOffset(CoreVariables.CHOSEN_NAME_CHARACTER);
            m_NameOffset      = names.GetFieldOffset(CoreVariables.CHOSEN_NAME);
            m_MaximumBytes    = names.GetFieldCount(CoreVariables.CHOSEN_NAME);
        }

        int IChosenNameStore.MaximumBytes => m_MaximumBytes;

        bool IChosenNameStore.TryGetName(ulong character, out string name)
        {
            int    record = FindRecord(character);
            byte[] text   = new byte[m_MaximumBytes];

            for (int i = 0; i < text.Length && record >= 0; i++)
            {
                text[i] = m_MemoryService.ReadByte(MemoryBank.Persistent, OffsetOf(record, m_NameOffset + i));
            }

            name = ChosenNameText.Read(text);

            return name != null;
        }

        void IChosenNameStore.SetName(ulong character, string name)
        {
            int record = FindRecord(character);

            if (record < 0)
            {
                record = FindRecord(0);
            }

#if UNITY_EDITOR
            if (record < 0)
            {
                throw new InvalidOperationException($"{CoreVariables.CHOSEN_NAMES} has no record for character {character:X16}'s name, as every record holds another's: give it more records");
            }
#endif

            byte[] text = Encoding.UTF8.GetBytes(name);

            m_MemoryService.WriteUlong(MemoryBank.Persistent, OffsetOf(record, m_CharacterOffset), character);

            for (int i = 0; i < m_MaximumBytes; i++)
            {
                WriteByte(record, m_NameOffset + i, i < text.Length ? text[i] : (byte)0);
            }
        }

        void IChosenNameStore.ClearName(ulong character)
        {
            int record = FindRecord(character);

            for (int i = 0; i < m_RecordSize && record >= 0; i++)
            {
                WriteByte(record, i, 0);
            }
        }

        // A character's record, or the first free one for zero; -1 for none.
        private int FindRecord(ulong character)
        {
            for (int i = 0; i < m_Count; i++)
            {
                if (m_MemoryService.ReadUlong(MemoryBank.Persistent, OffsetOf(i, m_CharacterOffset)) == character)
                {
                    return i;
                }
            }

            return -1;
        }

        private void WriteByte(int record, int offset, byte value)
        {
            m_MemoryService.WriteByte(MemoryBank.Persistent, OffsetOf(record, offset), value);
        }

        private ushort OffsetOf(int record, int offset) => (ushort)(m_Offset + record * m_RecordSize + offset);
    }
}
