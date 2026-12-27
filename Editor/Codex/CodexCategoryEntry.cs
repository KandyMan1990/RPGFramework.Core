using System;
using System.Collections.Generic;
using RPGFramework.Core.Memory;
using RPGFramework.Localisation;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// One of a codex's categories as an author writes it: the name its entries and a menu's entry name it by, the Byte
    /// array its entries' states are elements of, the one the state each was last read in is kept in, what each state is called, and the element its next entry is given.
    /// </summary>
    [Serializable]
    internal sealed class CodexCategoryEntry
    {
        internal const string NAME         = nameof(m_Name);
        internal const string ARRAY        = nameof(m_Array);
        internal const string READ_IN      = nameof(m_ReadIn);
        internal const string STATE_KEYS   = nameof(m_StateKeys);
        internal const string NEXT_ELEMENT = nameof(m_NextElement);

        [SerializeField, Tooltip("What the codex's entries and a menu's entries name the category by: Journal, Quests, Bestiary")]
        private string m_Name;

        [SerializeField, VariableName(VariableWidth.Byte, true), Tooltip("The Persistent Byte array of the variable map its entries keep their states in, an element each; give it room, as each entry made takes the next")]
        private string m_Array;

        [SerializeField, VariableName(VariableWidth.Byte, true), Tooltip("Another Persistent Byte array, at least as long, holding the state each entry was in when its page was last read, so the codex marks one not read since it was found or moved on; none to mark nothing")]
        private string m_ReadIn;

        [SerializeField, LocalisationKey, Tooltip("What each state is called on a row, from state 1: a quest's Started, Done and Failed; a state with none shows nothing")]
        private string[] m_StateKeys = System.Array.Empty<string>();

        // Only rises, so an element once given, and a save's state in it, never passes to another entry.
        [SerializeField, HideInInspector]
        private int m_NextElement;

        internal string Name => m_Name;

        internal string Array => m_Array;

        internal string ReadIn => m_ReadIn;

        internal IReadOnlyList<string> StateKeys => m_StateKeys;

        internal int NextElement => m_NextElement;
    }
}
