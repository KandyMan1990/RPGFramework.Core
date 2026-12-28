using System;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>What an effect reads from one of an entry's two arguments: what it is called on the entry, and what it holds.</summary>
    [Serializable]
    internal sealed class EffectArgumentDeclaration
    {
        internal const string LABEL = nameof(m_Label);
        internal const string KIND  = nameof(m_Kind);

        [SerializeField, Tooltip("What the argument is called on an entry with this effect: Amount, Statuses, Encounter")]
        private string m_Label;

        [SerializeField, Tooltip("What the argument holds: nothing, hidden on the entry; a number; a name, written as its hash; a yes or no, written as 1 or 0; or a status, picked from the Status Database, with Every status, written as 0")]
        private EffectArgumentKind m_Kind;

        internal string Label => m_Label;

        internal EffectArgumentKind Kind => m_Kind;
    }
}
