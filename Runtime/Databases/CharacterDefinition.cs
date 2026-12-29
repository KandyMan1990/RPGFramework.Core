using UnityEngine;

namespace RPGFramework.Core.Databases
{
    /// <summary>One of the game's characters as the game reads it: its name as the player reads it, its portrait and its class.</summary>
    public sealed class CharacterDefinition
    {
        private readonly CharacterPortraits m_Portraits;

        internal CharacterDefinition(ulong character, ulong nameKey, ulong nameSheet, ulong className, CharacterPortraits portraits)
        {
            m_Portraits = portraits;
            Character   = character;
            NameKey     = nameKey;
            NameSheet   = nameSheet;
            Class       = className;
        }

        /// <summary>The hash of the key of the character's name as the player reads it; 0 for one with none.</summary>
        public ulong NameKey { get; }

        /// <summary>The hash of the name of the sheet that key is in, for whoever shows it to load; 0 for one with none.</summary>
        public ulong NameSheet { get; }

        /// <summary>
        /// The picture the menus and the save slots show, made the first time it is asked for; null for a character with
        /// none, and for everyone while nothing holds the portraits (<see cref="ICharacterPortraitLoader" />).
        /// </summary>
        public Sprite Portrait => m_Portraits.GetPortrait(Character);

        internal ulong Character { get; }

        internal ulong Class { get; }
    }
}
