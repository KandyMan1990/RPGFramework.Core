namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// One of a codex's categories — a journal, a quest log, a bestiary — as its file holds it: its name's hash, and the
    /// keys of what its entries' states are called, from state 1: a quest's Started, Done and Failed.
    /// </summary>
    public sealed class CodexCategoryDefinition
    {
        private readonly ulong   m_Category;
        private readonly string  m_Array;
        private readonly string  m_ReadIn;
        private readonly ulong[] m_StateKeys;

        internal CodexCategoryDefinition(ulong category, string array, string readIn, ulong[] stateKeys)
        {
            m_Category  = category;
            m_Array     = array;
            m_ReadIn    = readIn;
            m_StateKeys = stateKeys;
        }

        /// <summary>The category's name hash, which a menu entry listing it names.</summary>
        public ulong Category => m_Category;

        /// <summary>The Byte array of the variable map its entries' states are elements of.</summary>
        internal string Array => m_Array;

        /// <summary>The Byte array holding the state each of them was last read in; empty where the category keeps none.</summary>
        internal string ReadIn => m_ReadIn;

        /// <summary>The hash of the key of what a state is called, <c>Sheet/Key</c>; 0 for state 0, or a state with no name.</summary>
        public ulong GetStateKey(byte state) => state == 0 || state > m_StateKeys.Length ? 0UL : m_StateKeys[state - 1];
    }
}
