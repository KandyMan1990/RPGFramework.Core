namespace RPGFramework.Core.Databases
{
    /// <summary>The shops a shop file holds, and the sound they trade with.</summary>
    internal sealed class ShopDatabase : IShopDatabase
    {
        private readonly ulong[]          m_Sheets;
        private readonly ulong            m_TradeSound;
        private readonly ShopDefinition[] m_Shops;

        internal ShopDatabase(ulong[] sheets, ulong tradeSound, ShopDefinition[] shops)
        {
            m_Sheets     = sheets;
            m_TradeSound = tradeSound;
            m_Shops      = shops;
        }

        ulong[] IShopDatabase.Sheets => m_Sheets;

        ulong IShopDatabase.TradeSound => m_TradeSound;

        bool IShopDatabase.TryGetDefinition(ulong shop, out ShopDefinition definition)
        {
            for (int i = 0; i < m_Shops.Length; i++)
            {
                if (m_Shops[i].Shop == shop)
                {
                    definition = m_Shops[i];
                    return true;
                }
            }

            definition = null;
            return false;
        }
    }
}
