namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// An entry a shop can sell or take — an item, a piece of equipment, a spell — as an author writes it: what the
    /// exports check and write of each.
    /// </summary>
    internal interface IGoodsEntry
    {
        /// <summary>What a shop's ware names the entry by.</summary>
        string Name { get; }

        /// <summary>What one costs in a shop; 0 for one no shop sells.</summary>
        uint Price { get; }

        /// <summary>What a shop gives for one; 0 for one no shop takes.</summary>
        uint SellPrice { get; }
    }
}
