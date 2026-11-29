using System;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>One of the kinds an item database declares: a name its items pick, and the icon they show.</summary>
    [Serializable]
    internal sealed class ItemKindEntry
    {
        internal const string NAME = nameof(m_Name);
        internal const string ICON = nameof(m_Icon);

        [SerializeField, Tooltip("What the items of this kind name it by: Key, Recovery, Ammunition")]
        private string m_Name;

        [SerializeField, Tooltip("The icon the items of this kind show in a list; none for no icon")]
        private Sprite m_Icon;

        internal string Name => m_Name;

        internal Sprite Icon => m_Icon;
    }
}
