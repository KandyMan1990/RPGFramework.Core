using System;
using RPGFramework.Localisation;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// One of the game's statuses as an author writes it: the name scripts, items and saves name it by, its name as the
    /// player reads it, its icon, whether it ends with the battle, what it stops outside one, and what it costs the party
    /// as it walks.
    /// </summary>
    [Serializable]
    internal sealed class StatusEntry
    {
        internal const string NAME                 = nameof(m_Name);
        internal const string NAME_KEY             = nameof(m_NameKey);
        internal const string ICON                 = nameof(m_Icon);
        internal const string ENDS_WITH_THE_BATTLE = nameof(m_EndsWithTheBattle);
        internal const string REFUSES_HEALING      = nameof(m_RefusesHealing);
        internal const string STOPS_CASTING        = nameof(m_StopsCasting);
        internal const string WALKING              = nameof(m_Walking);

        [SerializeField, Tooltip("What scripts, items and saves name the status by: Poison, Silence")]
        private string m_Name;

        [SerializeField, LocalisationKey, Tooltip("The status's name as the player reads it, where a menu shows names")]
        private string m_NameKey;

        [SerializeField, Tooltip("The icon the menus show for someone with it; none where they show names")]
        private Sprite m_Icon;

        [SerializeField, Tooltip("Whether no one keeps it once a battle is over, so no script or new game can give it")]
        private bool m_EndsWithTheBattle;

        [SerializeField, Tooltip("Whether Core's Heal does nothing for someone with it")]
        private bool m_RefusesHealing;

        [SerializeField, Tooltip("Whether someone with it can cast nothing in the menu")]
        private bool m_StopsCasting;

        [SerializeField, Tooltip("What it costs the party as the player walks")]
        private WalkingLossEntry m_Walking = new WalkingLossEntry();

        internal string Name => m_Name;

        internal string NameKey => m_NameKey;

        internal Sprite Icon => m_Icon;

        internal bool EndsWithTheBattle => m_EndsWithTheBattle;

        internal bool RefusesHealing => m_RefusesHealing;

        internal bool StopsCasting => m_StopsCasting;

        internal WalkingLossEntry Walking => m_Walking;
    }
}
