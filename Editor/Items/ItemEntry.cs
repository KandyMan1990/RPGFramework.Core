using System;
using RPGFramework.Core.Databases;
using RPGFramework.Localisation;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// One of the game's items as an author writes it: the name scripts and the variable map name it by, its name and
    /// its description as the player reads them, what the menu says as it is used or refused, its kind, what a shop asks
    /// and gives for it, where it can be used, and what using it does — its effect, whom it is used on, and the two
    /// arguments the effect reads.
    /// </summary>
    [Serializable]
    internal sealed class ItemEntry : IUsableEntry, IGoodsEntry
    {
        internal const string NAME             = nameof(m_Name);
        internal const string NAME_KEY         = nameof(m_NameKey);
        internal const string DESCRIPTION_KEY  = nameof(m_DescriptionKey);
        internal const string USED_TEXT        = nameof(m_UsedText);
        internal const string NO_EFFECT_TEXT   = nameof(m_NoEffectText);
        internal const string REFUSED_TEXT     = nameof(m_RefusedText);
        internal const string KIND             = nameof(m_Kind);
        internal const string PRICE            = nameof(m_Price);
        internal const string SELL_PRICE       = nameof(m_SellPrice);
        internal const string USABLE_IN_MENU   = nameof(m_UsableInMenu);
        internal const string USABLE_IN_BATTLE = nameof(m_UsableInBattle);
        internal const string EFFECT           = nameof(m_Effect);
        internal const string TARGET           = nameof(m_Target);
        internal const string FINDS_TARGET     = nameof(m_FindsTarget);
        internal const string FIRST_ARGUMENT   = nameof(m_FirstArgument);
        internal const string SECOND_ARGUMENT  = nameof(m_SecondArgument);

        [SerializeField, Tooltip("What scripts and the variable map name the item by; its hash is what an inventory slot holds")]
        private string m_Name;

        [SerializeField, LocalisationKey, Tooltip("The item's name as the player reads it")]
        private string m_NameKey;

        [SerializeField, LocalisationKey, Tooltip("What the item does, as the menus' help line shows it")]
        private string m_DescriptionKey;

        [SerializeField, LocalisationKey, Tooltip("What the menu says once the item has been used, waiting until it is read; none to say nothing. {Name} is whom it was used on, {Amount} what it did")]
        private string m_UsedText;

        [SerializeField, LocalisationKey, Tooltip("What the menu says where using the item would change nothing, and none is spent; none to say nothing")]
        private string m_NoEffectText;

        [SerializeField, LocalisationKey, Tooltip("What the menu says as the item is chosen where it cannot be used now, as a tent away from a save point; none to say nothing")]
        private string m_RefusedText;

        [SerializeField, KindName(ItemDatabaseAsset.KINDS), Tooltip("Which of the database's kinds the item is: the icon it shows, and where sorting puts it")]
        private string m_Kind;

        [SerializeField, Tooltip("What one costs in a shop; 0 for an item no shop sells")]
        private uint m_Price;

        [SerializeField, Tooltip("What a shop gives for one; 0 for an item no shop takes, as one the story needs")]
        private uint m_SellPrice;

        [SerializeField, Tooltip("Whether the menu can use the item")]
        private bool m_UsableInMenu;

        [SerializeField, Tooltip("Whether a battle can use the item")]
        private bool m_UsableInBattle;

        [SerializeField, EffectName(ItemDatabaseAsset.EFFECTS), Tooltip("What using the item does, one of the database's effects; none for an item that is never used")]
        private string m_Effect;

        [SerializeField, Tooltip("Whom the item is used on: no one, as one that starts a battle; one member; or all of them at once")]
        private ItemTarget m_Target;

        [SerializeField, Tooltip("Whether choosing whom starts on the first member the item would change, as a revive starts on the KO'd")]
        private bool m_FindsTarget;

        [SerializeField, EffectArgument(ItemDatabaseAsset.EFFECTS, EFFECT, 0), Tooltip("The first thing the effect reads, as the effect declares it")]
        private EffectArgument m_FirstArgument = new EffectArgument();

        [SerializeField, EffectArgument(ItemDatabaseAsset.EFFECTS, EFFECT, 1), Tooltip("The second thing the effect reads, as the effect declares it")]
        private EffectArgument m_SecondArgument = new EffectArgument();

        internal string Name => m_Name;

        internal string RefusedText => m_RefusedText;

        internal string Kind => m_Kind;

        internal string Effect => m_Effect;

        internal EffectArgument FirstArgument => m_FirstArgument;

        internal EffectArgument SecondArgument => m_SecondArgument;

        string IUsableEntry.Name => m_Name;

        string IUsableEntry.NameKey => m_NameKey;

        string IUsableEntry.DescriptionKey => m_DescriptionKey;

        string IUsableEntry.UsedText => m_UsedText;

        string IUsableEntry.NoEffectText => m_NoEffectText;

        string IUsableEntry.RefusedText => m_RefusedText;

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
