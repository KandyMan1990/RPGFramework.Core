namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// The game's shops, by their names' hashes, as the file the Shop Database's export wrote holds them. Loaded through
    /// <see cref="IShopDatabaseLoader" /> by whatever opens a shop, and let go once it is done with them. What a ware
    /// costs, and what it is, its <see cref="Shops.IGoodsProvider" /> says.
    /// </summary>
    public interface IShopDatabase
    {
        /// <summary>The sheets the shops' names are in, by the sheets' names' hashes, for whatever shows their text to load.</summary>
        ulong[] Sheets { get; }

        /// <summary>The name hash of the sound played as something is bought or sold, in every shop; 0 for Confirm.</summary>
        ulong TradeSound { get; }

        /// <summary>The shop this name's hash names; false for one the game does not have.</summary>
        bool TryGetDefinition(ulong shop, out ShopDefinition definition);
    }
}
