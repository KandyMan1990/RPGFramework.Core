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
    }

    /// <summary>
    /// Kept in the variable map, each entry an element of the Byte array its category names, so a save holds it and a new
    /// game starts from its default.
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
            VariableDefinition array = ArrayOf(entry);

            return m_MemoryService.ReadByte(array.Bank, Address(array, entry));
        }

        void ICodexStateStore.Raise(CodexEntryDefinition entry, byte state)
        {
            VariableDefinition array   = ArrayOf(entry);
            ushort             address = Address(array, entry);

            if (m_MemoryService.ReadByte(array.Bank, address) < state)
            {
                m_MemoryService.WriteByte(array.Bank, address, state);
            }
        }

        private VariableDefinition ArrayOf(CodexEntryDefinition entry)
        {
            m_VariableMap.TryGetVariable(entry.Array, out VariableDefinition array);

#if UNITY_EDITOR
            if (array == null)
            {
                throw new InvalidOperationException($"The variable map has no array {entry.Array}, which the codex file names. Export the codex again from the Codex Database's inspector");
            }
#endif

            return array;
        }

        private static ushort Address(VariableDefinition array, CodexEntryDefinition entry) => (ushort)(array.Offset + entry.Element);
    }
}
