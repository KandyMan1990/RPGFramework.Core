namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// One paragraph of a codex entry's text: the hash of its key, the entry it leads to where it is a link, and when it
    /// shows — the states of its entry, from one to another, both included, and the variables that must hold. Its picture
    /// is read through <see cref="ICodexDatabase.GetPicture(CodexParagraph)" />.
    /// </summary>
    public sealed class CodexParagraph
    {
        /// <summary>The picture of a paragraph with none.</summary>
        internal const ushort NO_PICTURE = ushort.MaxValue;

        private readonly ulong    m_TextKey;
        private readonly ulong    m_LeadsTo;
        private readonly ushort   m_Picture;
        private readonly byte     m_From;
        private readonly byte     m_To;
        private readonly string[] m_ShownWhen;

        internal CodexParagraph(ulong textKey, ulong leadsTo, ushort picture, byte from, byte to, string[] shownWhen)
        {
            m_TextKey   = textKey;
            m_LeadsTo   = leadsTo;
            m_Picture   = picture;
            m_From      = from;
            m_To        = to;
            m_ShownWhen = shownWhen;
        }

        /// <summary>
        /// The hash of the key of the paragraph's text, <c>Sheet/Key</c>: the title of the entry it leads to for a link
        /// given none of its own; 0 for a picture alone.
        /// </summary>
        public ulong TextKey => m_TextKey;

        /// <summary>The name hash of the entry the paragraph leads to; 0 for one that is no link.</summary>
        public ulong LeadsTo => m_LeadsTo;

        /// <summary>The Bool variables, by name, that must all hold for the paragraph to show; none for always.</summary>
        public string[] ShownWhen => m_ShownWhen;

        /// <summary>Where its picture comes among the codex's paragraphs' pictures; <see cref="NO_PICTURE" /> for none.</summary>
        internal ushort Picture => m_Picture;

        /// <summary>Whether the paragraph shows while its entry is in this state, <see cref="ShownWhen" /> apart.</summary>
        public bool Shows(byte state) => state >= m_From && state <= m_To;
    }
}
