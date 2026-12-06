using System;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>One of the kinds an item or equipment database declares: a name its entries pick, and the icon they show.</summary>
    [Serializable]
    internal sealed class KindEntry
    {
        internal const string NAME = nameof(m_Name);
        internal const string ICON = nameof(m_Icon);

        [SerializeField, Tooltip("What the entries of this kind name it by: Key, Recovery, Sword")]
        private string m_Name;

        [SerializeField, Tooltip("The icon the entries of this kind show in a list; none for no icon")]
        private Sprite m_Icon;

        internal string Name => m_Name;

        internal Sprite Icon => m_Icon;
    }
}
