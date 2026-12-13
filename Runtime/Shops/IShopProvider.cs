using RPGFramework.Core.Databases;

namespace RPGFramework.Core.Shops
{
    /// <summary>
    /// The game's say in what a shop asks and gives: a discount for who leads the party, a dearer shop, one that takes
    /// nothing but weapons. A game implements it and binds it in its global installer; Core binds one that changes
    /// nothing, so every shop trades at what the goods' own entries say.
    /// </summary>
    public interface IShopProvider
    {
        /// <summary>
        /// What one of the goods costs in this shop now, given what their entry says. Less than 1 is taken as 1, and goods
        /// whose entry says 0, which no shop sells, are never asked of.
        /// </summary>
        uint GetPrice(ulong shop, IGoodsDefinition goods, uint price);

        /// <summary>
        /// What this shop gives for one of the goods now, given what their entry says; 0 for goods this shop does not take.
        /// Goods whose entry says 0, which no shop takes, are never asked of.
        /// </summary>
        uint GetSellPrice(ulong shop, IGoodsDefinition goods, uint price);
    }

    /// <summary>The shops of a game that changes no price: Core binds it unless the game's installer binds its own.</summary>
    internal sealed class NullShopProvider : IShopProvider
    {
        uint IShopProvider.GetPrice(ulong shop, IGoodsDefinition goods, uint price) => price;

        uint IShopProvider.GetSellPrice(ulong shop, IGoodsDefinition goods, uint price) => price;
    }
}
