using System;
using System.Collections.Generic;
using RPGFramework.Core.Memory;
using RPGFramework.Localisation;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// One paragraph of a codex entry as an author writes it: its text, the entry it leads to, its picture, any of the
    /// three alone being enough, and the states of its entry and the variables it is shown for.
    /// </summary>
    [Serializable]
    internal sealed class CodexParagraphEntry
    {
        internal const string TEXT_KEY   = nameof(m_TextKey);
        internal const string LEADS_TO   = nameof(m_LeadsTo);
        internal const string PICTURE    = nameof(m_Picture);
        internal const string FROM       = nameof(m_From);
        internal const string TO         = nameof(m_To);
        internal const string SHOWN_WHEN = nameof(m_ShownWhen);

        internal const int FIRST_STATE = 1;
        internal const int LAST_STATE  = byte.MaxValue;

        [SerializeField, LocalisationKey, Tooltip("The paragraph's text; left empty, a link shows the title of the entry it leads to")]
        private string m_TextKey;

        [SerializeField, CodexEntryName, Tooltip("The entry the paragraph is a link to, shown once the player knows that entry; None for a paragraph that is no link")]
        private string m_LeadsTo;

        [SerializeField, Tooltip("The picture shown above the paragraph's text, or alone; none for none")]
        private Sprite m_Picture;

        [SerializeField, Range(0, LAST_STATE), Tooltip("The first state of its entry it shows at; 0 for state 1")]
        private int m_From;

        [SerializeField, Range(0, LAST_STATE), Tooltip("The last state of its entry it shows at; 0 for every state from its first")]
        private int m_To;

        [SerializeField, VariableName(VariableWidth.Bool), Tooltip("Bool variables that must all hold for the paragraph to show; none for always")]
        private string[] m_ShownWhen = Array.Empty<string>();

        internal string TextKey => m_TextKey;

        /// <summary>The name of the entry it leads to; empty for a paragraph that is no link.</summary>
        internal string LeadsTo => m_LeadsTo;

        internal Sprite Picture => m_Picture;

        /// <summary>The first state it shows at, state 1 where none is given.</summary>
        internal int From => m_From == 0 ? FIRST_STATE : m_From;

        /// <summary>The last state it shows at, the highest where none is given.</summary>
        internal int To => m_To == 0 ? LAST_STATE : m_To;

        internal IReadOnlyList<string> ShownWhen => m_ShownWhen;
    }
}
