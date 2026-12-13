namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// One of a shop's wares as its database's file holds it: which goods it is one of and its name there, and the
    /// variables it is on sale for. What it costs is its own.
    /// </summary>
    public sealed class ShopWare
    {
        private readonly ulong    m_Source;
        private readonly ulong    m_Goods;
        private readonly string[] m_ShownWhen;

        internal ShopWare(ulong source, ulong goods, string[] shownWhen)
        {
            m_Source    = source;
            m_Goods     = goods;
            m_ShownWhen = shownWhen;
        }

        /// <summary>The hash of the name of the goods the ware is one of: one of <see cref="GoodsSources" />, or a game's own.</summary>
        public ulong Source => m_Source;

        /// <summary>The ware's name hash among them: an item's, a piece's, a spell's.</summary>
        public ulong Goods => m_Goods;

        /// <summary>The Bool variables, by name, that must all hold for the ware to be on sale; none for always.</summary>
        public string[] ShownWhen => m_ShownWhen;
    }
}
