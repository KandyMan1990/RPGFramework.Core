using RPGFramework.Core.Databases;
using RPGFramework.Core.Shops;

namespace RPGFramework.Core.Tests.Shops
{
    /// <summary>A game whose shops all ask one price and give another, whatever the goods.</summary>
    internal sealed class FakeShopProvider : IShopProvider
    {
        private readonly uint m_Price;
        private readonly uint m_SellPrice;

        internal FakeShopProvider(uint price, uint sellPrice)
        {
            m_Price     = price;
            m_SellPrice = sellPrice;
        }

        uint IShopProvider.GetPrice(ulong shop, IGoodsDefinition goods, uint price) => m_Price;

        uint IShopProvider.GetSellPrice(ulong shop, IGoodsDefinition goods, uint price) => m_SellPrice;
    }
}
