using System;
using System.Collections.Generic;
using RPGFramework.Localisation;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// One of the game's shops as an author writes it: the name whatever opens it gives, its name as the player reads it,
    /// and what it sells.
    /// </summary>
    [Serializable]
    internal sealed class ShopEntry
    {
        internal const string NAME     = nameof(m_Name);
        internal const string NAME_KEY = nameof(m_NameKey);
        internal const string WARES    = nameof(m_Wares);

        [SerializeField, Tooltip("What opens the shop names it by, such as GeneralStore; its hash is what the game holds")]
        private string m_Name;

        [SerializeField, LocalisationKey, Tooltip("The shop's name as the player reads it, the menu's title")]
        private string m_NameKey;

        [SerializeField, Tooltip("What the shop sells, in the order it lists them")]
        private ShopWareEntry[] m_Wares = Array.Empty<ShopWareEntry>();

        internal string Name => m_Name;

        internal string NameKey => m_NameKey;

        internal IReadOnlyList<ShopWareEntry> Wares => m_Wares;
    }
}
