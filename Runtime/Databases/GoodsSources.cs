using RPGFramework.Hashing;
using Unity.Scripting.LifecycleManagement;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// The goods Core's own databases hold, each the hash of its name: what a shop's ware says it is one of, as an item
    /// and a piece of equipment may share a name. Core counts, gives and takes the items and the equipment; what it is to
    /// have a spell is the game's, so a game selling spells has an <see cref="Shops.IGoodsProvider" /> for them. A game
    /// names goods of its own the same way.
    /// </summary>
    [NoAutoStaticsCleanup]
    public static class GoodsSources
    {
        /// <summary>The name of the item database's items.</summary>
        public const string ITEMS = "Items";

        /// <summary>The name of the equipment database's pieces.</summary>
        public const string EQUIPMENT = "Equipment";

        /// <summary>The name of the spell database's spells.</summary>
        public const string SPELLS = "Spells";

        public static readonly ulong Items = Fnv1a64.Hash(ITEMS);

        public static readonly ulong Equipment = Fnv1a64.Hash(EQUIPMENT);

        public static readonly ulong Spells = Fnv1a64.Hash(SPELLS);
    }
}
