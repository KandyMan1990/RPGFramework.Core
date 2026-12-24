using System;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// One of the game's pieces of equipment as its database's file holds it: the hashes of its name, of the keys of its
    /// name and its description as the player reads them, and of its kind; what a shop asks and gives for it; and the
    /// characters who may wear it.
    /// </summary>
    public sealed class EquipmentDefinition : IGoodsDefinition
    {
        private readonly ulong   m_Piece;
        private readonly ulong   m_NameKey;
        private readonly ulong   m_DescriptionKey;
        private readonly ulong   m_Kind;
        private readonly uint    m_Price;
        private readonly uint    m_SellPrice;
        private readonly ulong[] m_WornBy;

        internal EquipmentDefinition(ulong piece, ulong nameKey, ulong descriptionKey, ulong kind, uint price, uint sellPrice, ulong[] wornBy)
        {
            m_Piece          = piece;
            m_NameKey        = nameKey;
            m_DescriptionKey = descriptionKey;
            m_Kind           = kind;
            m_Price          = price;
            m_SellPrice      = sellPrice;
            m_WornBy         = wornBy;
        }

        /// <summary>The piece's name hash, which a member's equipment and the equipment inventory hold.</summary>
        public ulong Piece => m_Piece;

        /// <summary>The hash of the key of the piece's name as the player reads it, <c>Sheet/Key</c>; 0 for none.</summary>
        public ulong NameKey => m_NameKey;

        /// <summary>The hash of the key of what the piece is, as the menus' help line shows it; 0 for none.</summary>
        public ulong DescriptionKey => m_DescriptionKey;

        /// <summary>The hash of the name of the piece's kind, one of those its database declares: the slots it goes in, its icon.</summary>
        public ulong Kind => m_Kind;

        /// <summary>What one costs in a shop, before the game changes it; 0 for a piece no shop sells.</summary>
        public uint Price => m_Price;

        /// <summary>What a shop gives for one, before the game changes it; 0 for a piece no shop takes.</summary>
        public uint SellPrice => m_SellPrice;

        ulong IGoodsDefinition.Source => GoodsSources.Equipment;

        ulong IGoodsDefinition.Name => m_Piece;

        ulong IGoodsDefinition.NameKey => m_NameKey;

        ulong IGoodsDefinition.DescriptionKey => m_DescriptionKey;

        long IGoodsDefinition.FirstArgument => 0;

        long IGoodsDefinition.SecondArgument => 0;

        ulong IGoodsDefinition.Kind => m_Kind;

        uint IGoodsDefinition.Price => m_Price;

        uint IGoodsDefinition.SellPrice => m_SellPrice;

        /// <summary>
        /// Whether the character of this name's hash may wear the piece: anyone where its entry names no one. Whatever
        /// else decides it — a level, what else is worn — is the game's.
        /// </summary>
        public bool CanBeWornBy(ulong character)
        {
            return m_WornBy.Length == 0 || Array.IndexOf(m_WornBy, character) >= 0;
        }
    }
}
