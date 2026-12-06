using System;
using System.Collections.Generic;
using RPGFramework.Core.Audio;
using RPGFramework.Localisation;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// One of the slots a member wears equipment in, as an author writes it: its name, its name as the player reads it,
    /// the kinds of piece it takes, whether it may be left empty, and the sound a piece going on in it plays.
    /// </summary>
    [Serializable]
    internal sealed class EquipSlotEntry
    {
        internal const string NAME         = nameof(m_Name);
        internal const string NAME_KEY     = nameof(m_NameKey);
        internal const string KINDS        = nameof(m_Kinds);
        internal const string CAN_BE_EMPTY = nameof(m_CanBeEmpty);
        internal const string SOUND        = nameof(m_Sound);

        [SerializeField, Tooltip("What the game's code and the menus' layouts name the slot by: Weapon, Armour, Accessory")]
        private string m_Name;

        [SerializeField, LocalisationKey, Tooltip("The slot's name as the player reads it")]
        private string m_NameKey;

        [SerializeField, KindName(EquipmentDatabaseAsset.KINDS), Tooltip("The kinds of piece the slot takes, of the database's kinds")]
        private string[] m_Kinds = Array.Empty<string>();

        [SerializeField, Tooltip("Whether the slot may be left empty, so what it holds can be taken off, as an accessory can")]
        private bool m_CanBeEmpty;

        [SerializeField, SoundName, Tooltip("What plays as a piece goes on in this slot; none plays Confirm")]
        private ulong m_Sound;

        internal string Name => m_Name;

        internal string NameKey => m_NameKey;

        internal IReadOnlyList<string> Kinds => m_Kinds;

        internal bool CanBeEmpty => m_CanBeEmpty;

        internal ulong Sound => m_Sound;
    }
}
