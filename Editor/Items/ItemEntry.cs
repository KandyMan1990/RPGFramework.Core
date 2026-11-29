using System;
using RPGFramework.Localisation;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// One of the game's items as an author writes it: the name scripts and the variable map name it by, its name and
    /// its description as the player reads them, its kind, and where it can be used.
    /// </summary>
    [Serializable]
    internal sealed class ItemEntry
    {
        internal const string NAME             = nameof(m_Name);
        internal const string NAME_KEY         = nameof(m_NameKey);
        internal const string DESCRIPTION_KEY  = nameof(m_DescriptionKey);
        internal const string KIND             = nameof(m_Kind);
        internal const string USABLE_IN_MENU   = nameof(m_UsableInMenu);
        internal const string USABLE_IN_BATTLE = nameof(m_UsableInBattle);

        [SerializeField, Tooltip("What scripts and the variable map name the item by; its hash is what an inventory slot holds")]
        private string m_Name;

        [SerializeField, LocalisationKey, Tooltip("The item's name as the player reads it")]
        private string m_NameKey;

        [SerializeField, LocalisationKey, Tooltip("What the item does, as the menus' help line shows it")]
        private string m_DescriptionKey;

        [SerializeField, ItemKindName, Tooltip("Which of the database's kinds the item is: the icon it shows, and where sorting puts it")]
        private string m_Kind;

        [SerializeField, Tooltip("Whether the menu can use the item")]
        private bool m_UsableInMenu;

        [SerializeField, Tooltip("Whether a battle can use the item")]
        private bool m_UsableInBattle;

        internal string Name => m_Name;

        internal string NameKey => m_NameKey;

        internal string DescriptionKey => m_DescriptionKey;

        internal string Kind => m_Kind;

        internal bool UsableInMenu => m_UsableInMenu;

        internal bool UsableInBattle => m_UsableInBattle;
    }
}
