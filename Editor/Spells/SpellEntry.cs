using System;
using RPGFramework.Core.Databases;
using RPGFramework.Localisation;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// One of the game's spells as an author writes it: the name the game's code and the variable map name it by, its
    /// name and its description as the player reads them, what the menu says as it is cast, what a shop asks and gives for
    /// it, where it can be cast, and what casting it does — its effect, whom it is cast on, and the two arguments the
    /// effect reads.
    /// </summary>
    [Serializable]
    internal sealed class SpellEntry : IUsableEntry, IGoodsEntry
    {
        internal const string NAME             = nameof(m_Name);
        internal const string NAME_KEY         = nameof(m_NameKey);
        internal const string DESCRIPTION_KEY  = nameof(m_DescriptionKey);
        internal const string USED_TEXT        = nameof(m_UsedText);
        internal const string NO_EFFECT_TEXT   = nameof(m_NoEffectText);
        internal const string PRICE            = nameof(m_Price);
        internal const string SELL_PRICE       = nameof(m_SellPrice);
        internal const string USABLE_IN_MENU   = nameof(m_UsableInMenu);
        internal const string USABLE_IN_BATTLE = nameof(m_UsableInBattle);
        internal const string EFFECT           = nameof(m_Effect);
        internal const string TARGET           = nameof(m_Target);
        internal const string FINDS_TARGET     = nameof(m_FindsTarget);
        internal const string FIRST_ARGUMENT   = nameof(m_FirstArgument);
        internal const string SECOND_ARGUMENT  = nameof(m_SecondArgument);

        [SerializeField, Tooltip("What the game's code and the variable map name the spell by; its hash is what a member's list of spells holds")]
        private string m_Name;

        [SerializeField, LocalisationKey, Tooltip("The spell's name as the player reads it")]
        private string m_NameKey;

        [SerializeField, LocalisationKey, Tooltip("What the spell does, as the menus' help line shows it")]
        private string m_DescriptionKey;

        [SerializeField, LocalisationKey, Tooltip("What the menu says once the spell has been cast, waiting until it is read; none to say nothing. {Name} is whom it was cast on, {Amount} what it did")]
        private string m_UsedText;

        [SerializeField, LocalisationKey, Tooltip("What the menu says where casting the spell would change nothing, and nothing is paid; none to say nothing")]
        private string m_NoEffectText;

        [SerializeField, Tooltip("What the spell costs in a shop; 0 for one no shop sells. What casting it costs is the game's own")]
        private uint m_Price;

        [SerializeField, Tooltip("What a shop gives for the spell; 0 for one no shop takes")]
        private uint m_SellPrice;

        [SerializeField, Tooltip("Whether the menu can cast the spell")]
        private bool m_UsableInMenu;

        [SerializeField, Tooltip("Whether a battle can cast the spell")]
        private bool m_UsableInBattle;

        [SerializeField, EffectName(SpellDatabaseAsset.EFFECTS), Tooltip("What casting the spell does, one of the database's effects; none for a spell with no effect of its own")]
        private string m_Effect;

        [SerializeField, Tooltip("Whom the spell is cast on: no one, as one that leaves a dungeon; one member; or all of them at once")]
        private ItemTarget m_Target;

        [SerializeField, Tooltip("Whether choosing whom starts on the first member the spell would change, as a revive starts on the KO'd")]
        private bool m_FindsTarget;

        [SerializeField, EffectArgument(SpellDatabaseAsset.EFFECTS, EFFECT, 0), Tooltip("The first thing the effect reads, as the effect declares it")]
        private EffectArgument m_FirstArgument = new EffectArgument();

        [SerializeField, EffectArgument(SpellDatabaseAsset.EFFECTS, EFFECT, 1), Tooltip("The second thing the effect reads, as the effect declares it")]
        private EffectArgument m_SecondArgument = new EffectArgument();

        internal string Name => m_Name;

        string IUsableEntry.Name => m_Name;

        string IUsableEntry.NameKey => m_NameKey;

        string IUsableEntry.DescriptionKey => m_DescriptionKey;

        string IUsableEntry.UsedText => m_UsedText;

        string IUsableEntry.NoEffectText => m_NoEffectText;

        string IUsableEntry.RefusedText => string.Empty;

        bool IUsableEntry.UsableInMenu => m_UsableInMenu;

        bool IUsableEntry.UsableInBattle => m_UsableInBattle;

        string IUsableEntry.Effect => m_Effect;

        ItemTarget IUsableEntry.Target => m_Target;

        bool IUsableEntry.FindsTarget => m_FindsTarget;

        EffectArgument IUsableEntry.FirstArgument => m_FirstArgument;

        EffectArgument IUsableEntry.SecondArgument => m_SecondArgument;

        string IGoodsEntry.Name => m_Name;

        uint IGoodsEntry.Price => m_Price;

        uint IGoodsEntry.SellPrice => m_SellPrice;
    }
}
