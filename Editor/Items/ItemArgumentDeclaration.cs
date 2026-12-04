using System;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>What an effect reads from one of an item's two arguments: what it is called on the item, and what it holds.</summary>
    [Serializable]
    internal sealed class ItemArgumentDeclaration
    {
        internal const string LABEL = nameof(m_Label);
        internal const string KIND  = nameof(m_Kind);

        [SerializeField, Tooltip("What the argument is called on an item with this effect: Amount, Statuses, Encounter")]
        private string m_Label;

        [SerializeField, Tooltip("What the argument holds: nothing, hidden on the item; a number; a name, written as its hash; or a yes or no, written as 1 or 0")]
        private ItemArgumentKind m_Kind;

        internal string Label => m_Label;

        internal ItemArgumentKind Kind => m_Kind;
    }
}
