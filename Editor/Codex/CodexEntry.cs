using System;
using System.Collections.Generic;
using RPGFramework.Localisation;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// One of a codex's entries as an author writes it: the name scripts and a battle find it by, its category, the element
    /// of its category's array its state is kept in, its title and picture, the state it is listed from, and its paragraphs.
    /// </summary>
    [Serializable]
    internal sealed class CodexEntry
    {
        internal const string NAME        = nameof(m_Name);
        internal const string CATEGORY    = nameof(m_Category);
        internal const string ELEMENT     = nameof(m_Element);
        internal const string TITLE_KEY   = nameof(m_TitleKey);
        internal const string PICTURE     = nameof(m_Picture);
        internal const string LISTED_FROM = nameof(m_ListedFrom);
        internal const string PARAGRAPHS  = nameof(m_Paragraphs);

        internal const int NO_ELEMENT = -1;

        [SerializeField, Tooltip("What scripts name the entry by; a battle finds an enemy's entry by the enemy's name")]
        private string m_Name;

        [SerializeField, KindName(CodexDatabaseAsset.CATEGORIES), Tooltip("Which of the codex's categories lists the entry; choosing another gives it the next element of that category's array")]
        private string m_Category;

        [SerializeField, HideInInspector]
        private int m_Element = NO_ELEMENT;

        [SerializeField, LocalisationKey, Tooltip("The entry's title as the player reads it")]
        private string m_TitleKey;

        [SerializeField, Tooltip("The picture the entry shows; none for none")]
        private Sprite m_Picture;

        [SerializeField, Range(1, byte.MaxValue), Tooltip("The state from which the entry is listed; below it, it stays unknown")]
        private int m_ListedFrom = 1;

        [SerializeField, Tooltip("The entry's page, a paragraph each: a text, a picture, or a link to another entry, each shown for a range of its states")]
        private CodexParagraphEntry[] m_Paragraphs = Array.Empty<CodexParagraphEntry>();

        internal string Name => m_Name;

        internal string Category => m_Category;

        internal int Element => m_Element;

        internal string TitleKey => m_TitleKey;

        internal Sprite Picture => m_Picture;

        internal int ListedFrom => m_ListedFrom;

        internal IReadOnlyList<CodexParagraphEntry> Paragraphs => m_Paragraphs;
    }
}
