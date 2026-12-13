using System;
using System.Collections.Generic;
using RPGFramework.Localisation;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// One of the game's pieces of equipment as an author writes it: the name the game's code and the variable map name
    /// it by, its name and its description as the player reads them, its kind, what a shop asks and gives for it, and the
    /// characters who may wear it.
    /// </summary>
    [Serializable]
    internal sealed class EquipmentEntry : IGoodsEntry
    {
        internal const string NAME            = nameof(m_Name);
        internal const string NAME_KEY        = nameof(m_NameKey);
        internal const string DESCRIPTION_KEY = nameof(m_DescriptionKey);
        internal const string KIND            = nameof(m_Kind);
        internal const string PRICE           = nameof(m_Price);
        internal const string SELL_PRICE      = nameof(m_SellPrice);
        internal const string WORN_BY         = nameof(m_WornBy);

        [SerializeField, Tooltip("What the game's code and the variable map name the piece by; its hash is what a member's equipment and the equipment inventory hold")]
        private string m_Name;

        [SerializeField, LocalisationKey, Tooltip("The piece's name as the player reads it")]
        private string m_NameKey;

        [SerializeField, LocalisationKey, Tooltip("What the piece is, as the menus' help line shows it")]
        private string m_DescriptionKey;

        [SerializeField, KindName(EquipmentDatabaseAsset.KINDS), Tooltip("Which of the database's kinds the piece is: the slots that take it, and the icon it shows")]
        private string m_Kind;

        [SerializeField, Tooltip("What one costs in a shop; 0 for a piece no shop sells")]
        private uint m_Price;

        [SerializeField, Tooltip("What a shop gives for one; 0 for a piece no shop takes")]
        private uint m_SellPrice;

        [SerializeField, CharacterName, Tooltip("The characters who may wear the piece; none means anyone. Anything else that decides it — a level, what else is worn — is the game's code")]
        private string[] m_WornBy = Array.Empty<string>();

        internal string Name => m_Name;

        internal string NameKey => m_NameKey;

        internal string DescriptionKey => m_DescriptionKey;

        internal string Kind => m_Kind;

        internal IReadOnlyList<string> WornBy => m_WornBy;

        string IGoodsEntry.Name => m_Name;

        uint IGoodsEntry.Price => m_Price;

        uint IGoodsEntry.SellPrice => m_SellPrice;
    }
}
