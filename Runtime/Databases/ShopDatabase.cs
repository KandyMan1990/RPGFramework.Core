namespace RPGFramework.Core.Databases
{
    /// <summary>The shops a shop file holds, and the sound they trade with.</summary>
    internal sealed class ShopDatabase : IShopDatabase
    {
        private readonly string[]         m_SheetNames;
        private readonly ulong            m_TradeSound;
        private readonly ShopDefinition[] m_Shops;

        internal ShopDatabase(string[] sheetNames, ulong tradeSound, ShopDefinition[] shops)
        {
            m_SheetNames = sheetNames;
            m_TradeSound = tradeSound;
            m_Shops      = shops;
        }

        string[] IShopDatabase.SheetNames => m_SheetNames;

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
