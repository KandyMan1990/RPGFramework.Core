using System.Collections.Generic;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// One entry of a codex as its file holds it: the hashes of its name, its category and its title's key; the state it
    /// is listed from; and its paragraphs, each shown for a range of its states. Its state is read through
    /// <see cref="Store.ICodexStateStore" />, its picture through <see cref="ICodexDatabase.GetPicture" />.
    /// </summary>
    public sealed class CodexEntryDefinition
    {
        private readonly ulong            m_Entry;
        private readonly ulong            m_Category;
        private readonly ulong            m_TitleKey;
        private readonly string           m_Array;
        private readonly string           m_ReadIn;
        private readonly ushort           m_Element;
        private readonly byte             m_ListedFrom;
        private readonly CodexParagraph[] m_Paragraphs;

        internal CodexEntryDefinition(ulong            entry,
                                      ulong            category,
                                      ulong            titleKey,
                                      string           array,
                                      string           readIn,
                                      ushort           element,
                                      byte             listedFrom,
                                      CodexParagraph[] paragraphs)
        {
            m_Entry      = entry;
            m_Category   = category;
            m_TitleKey   = titleKey;
            m_Array      = array;
            m_ReadIn     = readIn;
            m_Element    = element;
            m_ListedFrom = listedFrom;
            m_Paragraphs = paragraphs;
        }

        /// <summary>The entry's name hash, which a script names it by, and a battle by its enemy's name.</summary>
        public ulong Entry => m_Entry;

        /// <summary>The name hash of the category it is listed in.</summary>
        public ulong Category => m_Category;

        /// <summary>The hash of the key of the entry's title, <c>Sheet/Key</c>; 0 for none.</summary>
        public ulong TitleKey => m_TitleKey;

        /// <summary>Its paragraphs, in order, each shown for a range of its states and while its variables hold.</summary>
        public IReadOnlyList<CodexParagraph> Paragraphs => m_Paragraphs;

        /// <summary>The Byte array its state is an element of: its category's.</summary>
        internal string Array => m_Array;

        /// <summary>The Byte array the state it was last read in is an element of; empty where its category keeps none.</summary>
        internal string ReadIn => m_ReadIn;

        /// <summary>Which element of <see cref="Array" /> holds its state, and of <see cref="ReadIn" /> the one it was read in.</summary>
        internal ushort Element => m_Element;

        /// <summary>The first state the entry is listed in, which makes it known.</summary>
        public byte ListedFrom => m_ListedFrom;

        /// <summary>Whether the entry is listed while it is in this state; never at 0, while it is unknown.</summary>
        public bool IsListed(byte state) => state >= m_ListedFrom;
    }
}
