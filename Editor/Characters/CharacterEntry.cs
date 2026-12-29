using System;
using RPGFramework.Localisation;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// One of the game's characters as an author writes it: the name scripts and the variable map name it by, its name as the
    /// player reads it, its portrait and its class.
    /// </summary>
    [Serializable]
    internal sealed class CharacterEntry
    {
        internal const string NAME     = nameof(m_Name);
        internal const string NAME_KEY = nameof(m_NameKey);
        internal const string PORTRAIT = nameof(m_Portrait);
        internal const string CLASS    = nameof(m_Class);

        [SerializeField, Tooltip("What scripts and the variable map name the character by; its hash is what a record holds")]
        private string m_Name;

        [SerializeField, LocalisationKey, Tooltip("The character's name as the player reads it")]
        private string m_NameKey;

        [SerializeField, Tooltip("The picture the menus and the save slots show")]
        private Sprite m_Portrait;

        [SerializeField, ClassName, Tooltip("The class whose levels the character goes through; none for one who gains none")]
        private string m_Class;

        internal string Name => m_Name;

        internal string NameKey => m_NameKey;

        internal Sprite Portrait => m_Portrait;

        internal string Class => m_Class;
    }
}
