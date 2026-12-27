namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// One of the game's spells as its database's file holds it: the hashes of its name and of the keys of its name, its
    /// description and what casting it says as the player reads them; what a shop asks and gives for it; where it can be
    /// cast; the effect casting it has, whom it is cast on and the two arguments the effect reads; and where it comes in
    /// the database's order.
    /// </summary>
    public sealed class SpellDefinition : IGoodsDefinition
    {
        private readonly ulong      m_Spell;
        private readonly ulong      m_NameKey;
        private readonly ulong      m_DescriptionKey;
        private readonly ulong      m_UsedTextKey;
        private readonly ulong      m_NoEffectTextKey;
        private readonly uint       m_Price;
        private readonly uint       m_SellPrice;
        private readonly bool       m_UsableInMenu;
        private readonly bool       m_UsableInBattle;
        private readonly ulong      m_Effect;
        private readonly ItemTarget m_Target;
        private readonly bool       m_FindsTarget;
        private readonly long       m_FirstArgument;
        private readonly long       m_SecondArgument;
        private readonly int        m_Order;

        internal SpellDefinition(ulong      spell,
                                 ulong      nameKey,
                                 ulong      descriptionKey,
                                 ulong      usedTextKey,
                                 ulong      noEffectTextKey,
                                 uint       price,
                                 uint       sellPrice,
                                 bool       usableInMenu,
                                 bool       usableInBattle,
                                 ulong      effect,
                                 ItemTarget target,
                                 bool       findsTarget,
                                 long       firstArgument,
                                 long       secondArgument,
                                 int        order)
        {
            m_Spell           = spell;
            m_NameKey         = nameKey;
            m_DescriptionKey  = descriptionKey;
            m_UsedTextKey     = usedTextKey;
            m_NoEffectTextKey = noEffectTextKey;
            m_Price           = price;
            m_SellPrice       = sellPrice;
            m_UsableInMenu    = usableInMenu;
            m_UsableInBattle  = usableInBattle;
            m_Effect          = effect;
            m_Target          = target;
            m_FindsTarget     = findsTarget;
            m_FirstArgument   = firstArgument;
            m_SecondArgument  = secondArgument;
            m_Order           = order;
        }

        /// <summary>The spell's name hash, which the game's lists of who can cast what hold.</summary>
        public ulong Spell => m_Spell;

        /// <summary>The hash of the key of the spell's name as the player reads it, <c>Sheet/Key</c>; 0 for none.</summary>
        public ulong NameKey => m_NameKey;

        /// <summary>The hash of the key of what the spell does, as the menus' help line shows it; 0 for none.</summary>
        public ulong DescriptionKey => m_DescriptionKey;

        /// <summary>The hash of the key of what the menu says once the spell has been cast; 0 to say nothing.</summary>
        public ulong UsedTextKey => m_UsedTextKey;

        /// <summary>The hash of the key of what the menu says where casting the spell would change nothing; 0 to say nothing.</summary>
        public ulong NoEffectTextKey => m_NoEffectTextKey;

        /// <summary>What the spell costs in a shop, before the game changes it; 0 for one no shop sells.</summary>
        public uint Price => m_Price;

        /// <summary>What a shop gives for the spell, before the game changes it; 0 for one no shop takes.</summary>
        public uint SellPrice => m_SellPrice;

        /// <summary>Whether the menu can cast the spell.</summary>
        public bool UsableInMenu => m_UsableInMenu;

        /// <summary>Whether a battle can cast the spell.</summary>
        public bool UsableInBattle => m_UsableInBattle;

        /// <summary>The hash of the name of what casting the spell does, one of the effects its database declares; 0 for a spell with none.</summary>
        public ulong Effect => m_Effect;

        /// <summary>Whom the spell is cast on.</summary>
        public ItemTarget Target => m_Target;

        /// <summary>Whether choosing whom starts on the first member the spell would change, as a revive starts on the KO'd.</summary>
        public bool FindsTarget => m_FindsTarget;

        /// <summary>The effect's first argument: a number, or a name's hash as its bits, as the effect declares it.</summary>
        public long FirstArgument => m_FirstArgument;

        /// <summary>The effect's second argument: a number, or a name's hash as its bits, as the effect declares it.</summary>
        public long SecondArgument => m_SecondArgument;

        /// <summary>Where the database lists the spell among its spells, from 0.</summary>
        public int Order => m_Order;

        ulong IGoodsDefinition.Source => GoodsSources.Spells;

        ulong IGoodsDefinition.Name => m_Spell;

        ulong IGoodsDefinition.NameKey => m_NameKey;

        ulong IGoodsDefinition.DescriptionKey => m_DescriptionKey;

        long IGoodsDefinition.FirstArgument => m_FirstArgument;

        long IGoodsDefinition.SecondArgument => m_SecondArgument;

        ulong IGoodsDefinition.Kind => 0;

        uint IGoodsDefinition.Price => m_Price;

        uint IGoodsDefinition.SellPrice => m_SellPrice;
    }
}
