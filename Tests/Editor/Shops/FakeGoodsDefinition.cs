using RPGFramework.Core.Databases;

namespace RPGFramework.Core.Tests.Shops
{
    /// <summary>One of a game's own goods, at the prices given, with no text and no kind.</summary>
    internal sealed class FakeGoodsDefinition : IGoodsDefinition
    {
        private readonly ulong m_Source;
        private readonly ulong m_Name;
        private readonly uint  m_Price;
        private readonly uint  m_SellPrice;

        internal FakeGoodsDefinition(ulong source, ulong name, uint price, uint sellPrice)
        {
            m_Source    = source;
            m_Name      = name;
            m_Price     = price;
            m_SellPrice = sellPrice;
        }

        ulong IGoodsDefinition.Source => m_Source;

        ulong IGoodsDefinition.Name => m_Name;

        ulong IGoodsDefinition.NameKey => 0;

        ulong IGoodsDefinition.DescriptionKey => 0;

        long IGoodsDefinition.FirstArgument => 0;

        long IGoodsDefinition.SecondArgument => 0;

        ulong IGoodsDefinition.Kind => 0;

        uint IGoodsDefinition.Price => m_Price;

        uint IGoodsDefinition.SellPrice => m_SellPrice;
    }
}
