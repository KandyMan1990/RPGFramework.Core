namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// One of the game's items as its database's file holds it: the hashes of its name, of the keys of its name, its
    /// description and what using it says as the player reads them, and of its kind; what a shop asks and gives for it;
    /// where it can be used; the effect using it has, whom it is used on and the two arguments the effect reads; and where
    /// it and its kind come in the database's order.
    /// </summary>
    public sealed class ItemDefinition : IGoodsDefinition
    {
        private readonly ulong      m_Item;
        private readonly ulong      m_NameKey;
        private readonly ulong      m_DescriptionKey;
        private readonly ulong      m_UsedTextKey;
        private readonly ulong      m_NoEffectTextKey;
        private readonly ulong      m_RefusedTextKey;
        private readonly ulong      m_Kind;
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
        private readonly int        m_KindOrder;

        internal ItemDefinition(ulong      item,
                                ulong      nameKey,
                                ulong      descriptionKey,
                                ulong      usedTextKey,
                                ulong      noEffectTextKey,
                                ulong      refusedTextKey,
                                ulong      kind,
                                uint       price,
                                uint       sellPrice,
                                bool       usableInMenu,
                                bool       usableInBattle,
                                ulong      effect,
                                ItemTarget target,
                                bool       findsTarget,
                                long       firstArgument,
                                long       secondArgument,
                                int        order,
                                int        kindOrder)
        {
            m_Item            = item;
            m_NameKey         = nameKey;
            m_DescriptionKey  = descriptionKey;
            m_UsedTextKey     = usedTextKey;
            m_NoEffectTextKey = noEffectTextKey;
            m_RefusedTextKey  = refusedTextKey;
            m_Kind            = kind;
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
            m_KindOrder       = kindOrder;
        }

        /// <summary>The item's name hash, which scripts write as its name and an inventory slot holds.</summary>
        public ulong Item => m_Item;

        /// <summary>The hash of the key of the item's name as the player reads it, <c>Sheet/Key</c>; 0 for none.</summary>
        public ulong NameKey => m_NameKey;

        /// <summary>The hash of the key of what the item does, as the menus' help line shows it; 0 for none.</summary>
        public ulong DescriptionKey => m_DescriptionKey;

        /// <summary>The hash of the key of what the menu says once the item has been used; 0 to say nothing.</summary>
        public ulong UsedTextKey => m_UsedTextKey;

        /// <summary>The hash of the key of what the menu says where using the item would change nothing; 0 to say nothing.</summary>
        public ulong NoEffectTextKey => m_NoEffectTextKey;

        /// <summary>The hash of the key of what the menu says of the item where it cannot be used now; 0 to say nothing.</summary>
        public ulong RefusedTextKey => m_RefusedTextKey;

        /// <summary>The hash of the item's kind, one of the kinds its database declares.</summary>
        public ulong Kind => m_Kind;

        /// <summary>What one costs in a shop, before the game changes it; 0 for an item no shop sells.</summary>
        public uint Price => m_Price;

        /// <summary>What a shop gives for one, before the game changes it; 0 for an item no shop takes.</summary>
        public uint SellPrice => m_SellPrice;

        /// <summary>Whether the menu can use the item.</summary>
        public bool UsableInMenu => m_UsableInMenu;

        /// <summary>Whether a battle can use the item.</summary>
        public bool UsableInBattle => m_UsableInBattle;

        /// <summary>
        /// The hash of the name of what using the item does, one of the effects its database declares, which the game's
        /// <see cref="Items.IItemEffectDatabase" /> holds the code of; 0 for an item with none.
        /// </summary>
        public ulong Effect => m_Effect;

        /// <summary>Whom the item is used on.</summary>
        public ItemTarget Target => m_Target;

        /// <summary>Whether choosing whom starts on the first member the item would change, as a revive starts on the KO'd.</summary>
        public bool FindsTarget => m_FindsTarget;

        /// <summary>The effect's first argument: a number, or a name's hash as its bits, as the effect declares it.</summary>
        public long FirstArgument => m_FirstArgument;

        /// <summary>The effect's second argument: a number, or a name's hash as its bits, as the effect declares it.</summary>
        public long SecondArgument => m_SecondArgument;

        /// <summary>Where the database lists the item among its items, from 0.</summary>
        public int Order => m_Order;

        /// <summary>Where the database lists the item's kind among its kinds, from 0.</summary>
        public int KindOrder => m_KindOrder;

        ulong IGoodsDefinition.Source => GoodsSources.Items;

        ulong IGoodsDefinition.Name => m_Item;

        ulong IGoodsDefinition.NameKey => m_NameKey;

        ulong IGoodsDefinition.DescriptionKey => m_DescriptionKey;

        long IGoodsDefinition.FirstArgument => m_FirstArgument;

        long IGoodsDefinition.SecondArgument => m_SecondArgument;

        ulong IGoodsDefinition.Kind => m_Kind;

        uint IGoodsDefinition.Price => m_Price;

        uint IGoodsDefinition.SellPrice => m_SellPrice;
    }
}
