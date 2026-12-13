using System.Collections.Generic;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// One of the game's shops as its database's file holds it: the hashes of its name and of the key of its name as the
    /// player reads it, and its wares in order.
    /// </summary>
    public sealed class ShopDefinition
    {
        private readonly ulong      m_Shop;
        private readonly ulong      m_NameKey;
        private readonly ShopWare[] m_Wares;

        internal ShopDefinition(ulong shop, ulong nameKey, ShopWare[] wares)
        {
            m_Shop    = shop;
            m_NameKey = nameKey;
            m_Wares   = wares;
        }

        /// <summary>The shop's name hash, which whatever opens the shop gives.</summary>
        public ulong Shop => m_Shop;

        /// <summary>The hash of the key of the shop's name as the player reads it, <c>Sheet/Key</c>; 0 for none.</summary>
        public ulong NameKey => m_NameKey;

        /// <summary>What the shop sells, in order, whether or not each is on sale now.</summary>
        public IReadOnlyList<ShopWare> Wares => m_Wares;
    }
}
