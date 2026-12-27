using RPGFramework.Core.Databases;
using RPGFramework.Core.Memory;
#if UNITY_EDITOR
using System;
#endif

namespace RPGFramework.Core.Store
{
    /// <summary>
    /// The state of each of the codex's entries: 0 while it is unknown, and above that what its category says — a quest
    /// started, done or failed; an enemy met or beaten. A field's script sets one as it likes; a battle only raises one.
    /// </summary>
    public interface ICodexStateStore
    {
        /// <summary>The entry's state now.</summary>
        byte Read(CodexEntryDefinition entry);

        /// <summary>Puts the entry in this state, unless it is already in a higher one.</summary>
        void Raise(CodexEntryDefinition entry, byte state);

        /// <summary>
        /// Whether the entry is listed and has not been read in the state it is in now: just found, or moved on since. Never
        /// where its category keeps no reading.
        /// </summary>
        bool IsUnread(CodexEntryDefinition entry);

        /// <summary>The entry has been read as it is now.</summary>
        void MarkRead(CodexEntryDefinition entry);
    }

    /// <summary>
    /// Kept in the variable map, each entry an element of the Byte array its category names, and the state it was last read
    /// in the same element of the category's other, so a save holds both and a new game starts from their defaults.
    /// </summary>
    internal sealed class CodexStateStore : ICodexStateStore
    {
        private readonly IMemoryService m_MemoryService;
        private readonly IVariableMap   m_VariableMap;

        public CodexStateStore(IMemoryService memoryService, IVariableMap variableMap)
        {
            m_MemoryService = memoryService;
            m_VariableMap   = variableMap;
        }

        byte ICodexStateStore.Read(CodexEntryDefinition entry)
        {
            return ReadFrom(entry.Array, entry);
        }

        void ICodexStateStore.Raise(CodexEntryDefinition entry, byte state)
        {
            if (ReadFrom(entry.Array, entry) < state)
            {
                WriteTo(entry.Array, entry, state);
            }
        }

        bool ICodexStateStore.IsUnread(CodexEntryDefinition entry)
        {
            if (string.IsNullOrEmpty(entry.ReadIn))
            {
                return false;
            }

            byte state = ReadFrom(entry.Array, entry);

            return entry.IsListed(state) && ReadFrom(entry.ReadIn, entry) != state;
        }

        void ICodexStateStore.MarkRead(CodexEntryDefinition entry)
        {
            if (!string.IsNullOrEmpty(entry.ReadIn))
            {
                WriteTo(entry.ReadIn, entry, ReadFrom(entry.Array, entry));
            }
        }

        private byte ReadFrom(string arrayName, CodexEntryDefinition entry)
        {
            VariableDefinition array = Find(arrayName);

            return m_MemoryService.ReadByte(array.Bank, Address(array, entry));
        }

        private void WriteTo(string arrayName, CodexEntryDefinition entry, byte state)
        {
            VariableDefinition array = Find(arrayName);

            m_MemoryService.WriteByte(array.Bank, Address(array, entry), state);
        }

        private VariableDefinition Find(string arrayName)
        {
            m_VariableMap.TryGetVariable(arrayName, out VariableDefinition array);

#if UNITY_EDITOR
            if (array == null)
            {
                throw new InvalidOperationException($"The variable map has no array {arrayName}, which the codex file names. Export the codex again from the Codex Database's inspector");
            }
#endif

            return array;
        }

        private static ushort Address(VariableDefinition array, CodexEntryDefinition entry) => (ushort)(array.Offset + entry.Element);
    }
}
