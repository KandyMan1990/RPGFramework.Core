using System;
using RPGFramework.Localisation;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>One paragraph of a codex entry as an author writes it: its text, and the states of its entry it shows at.</summary>
    [Serializable]
    internal sealed class CodexParagraphEntry
    {
        internal const string TEXT_KEY = nameof(m_TextKey);
        internal const string FROM     = nameof(m_From);
        internal const string TO       = nameof(m_To);

        internal const int FIRST_STATE = 1;
        internal const int LAST_STATE  = byte.MaxValue;

        [SerializeField, LocalisationKey, Tooltip("The paragraph's text")]
        private string m_TextKey;

        [SerializeField, Range(0, LAST_STATE), Tooltip("The first state of its entry it shows at; 0 for state 1")]
        private int m_From;

        [SerializeField, Range(0, LAST_STATE), Tooltip("The last state of its entry it shows at; 0 for every state from its first")]
        private int m_To;

        internal string TextKey => m_TextKey;

        /// <summary>The first state it shows at, state 1 where none is given.</summary>
        internal int From => m_From == 0 ? FIRST_STATE : m_From;

        /// <summary>The last state it shows at, the highest where none is given.</summary>
        internal int To => m_To == 0 ? LAST_STATE : m_To;
    }
}
