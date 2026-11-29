namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// One of the game's items as its database's file holds it: the hashes of its name, of the keys of its name and its
    /// description as the player reads them, and of its kind; where it can be used; and where it and its kind come in
    /// the database's order.
    /// </summary>
    public sealed class ItemDefinition
    {
        private readonly ulong m_Item;
        private readonly ulong m_NameKey;
        private readonly ulong m_DescriptionKey;
        private readonly ulong m_Kind;
        private readonly bool  m_UsableInMenu;
        private readonly bool  m_UsableInBattle;
        private readonly int   m_Order;
        private readonly int   m_KindOrder;

        internal ItemDefinition(ulong item,
                                ulong nameKey,
                                ulong descriptionKey,
                                ulong kind,
                                bool  usableInMenu,
                                bool  usableInBattle,
                                int   order,
                                int   kindOrder)
        {
            m_Item           = item;
            m_NameKey        = nameKey;
            m_DescriptionKey = descriptionKey;
            m_Kind           = kind;
            m_UsableInMenu   = usableInMenu;
            m_UsableInBattle = usableInBattle;
            m_Order          = order;
            m_KindOrder      = kindOrder;
        }

        /// <summary>The item's name hash, which scripts write as its name and an inventory slot holds.</summary>
        public ulong Item => m_Item;

        /// <summary>The hash of the key of the item's name as the player reads it, <c>Sheet/Key</c>; 0 for none.</summary>
        public ulong NameKey => m_NameKey;

        /// <summary>The hash of the key of what the item does, as the menus' help line shows it; 0 for none.</summary>
        public ulong DescriptionKey => m_DescriptionKey;

        /// <summary>The hash of the item's kind, one of the kinds its database declares.</summary>
        public ulong Kind => m_Kind;

        /// <summary>Whether the menu can use the item.</summary>
        public bool UsableInMenu => m_UsableInMenu;

        /// <summary>Whether a battle can use the item.</summary>
        public bool UsableInBattle => m_UsableInBattle;

        /// <summary>Where the database lists the item among its items, from 0.</summary>
        public int Order => m_Order;

        /// <summary>Where the database lists the item's kind among its kinds, from 0.</summary>
        public int KindOrder => m_KindOrder;
    }
}
