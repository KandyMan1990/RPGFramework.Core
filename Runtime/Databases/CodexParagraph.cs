namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// One paragraph of a codex entry's text: the hash of its key, and the states of its entry it shows at, from one to
    /// another, both included.
    /// </summary>
    public sealed class CodexParagraph
    {
        private readonly ulong m_TextKey;
        private readonly byte  m_From;
        private readonly byte  m_To;

        internal CodexParagraph(ulong textKey, byte from, byte to)
        {
            m_TextKey = textKey;
            m_From    = from;
            m_To      = to;
        }

        /// <summary>The hash of the key of the paragraph's text, <c>Sheet/Key</c>.</summary>
        public ulong TextKey => m_TextKey;

        /// <summary>Whether the paragraph shows while its entry is in this state.</summary>
        public bool Shows(byte state) => state >= m_From && state <= m_To;
    }
}
