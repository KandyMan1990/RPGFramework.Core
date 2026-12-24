namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// What a shop reads of what it sells and takes, whatever it is: an <see cref="ItemDefinition" />, an
    /// <see cref="EquipmentDefinition" />, a <see cref="SpellDefinition" />, or a game's own goods, as their
    /// <see cref="Shops.IGoodsProvider" /> describes them.
    /// </summary>
    public interface IGoodsDefinition
    {
        /// <summary>The hash of the name of the goods it is one of, whose provider counts, gives and takes it: <see cref="GoodsSources" />'s or a game's.</summary>
        ulong Source { get; }

        /// <summary>The name's hash, which its inventory's slot holds; a game's goods the party has may be numbered as the game likes.</summary>
        ulong Name { get; }

        /// <summary>The hash of the key of its name as the player reads it, <c>Sheet/Key</c>; 0 for none.</summary>
        ulong NameKey { get; }

        /// <summary>The hash of the key of what it is, as the menus' help line shows it; 0 for none.</summary>
        ulong DescriptionKey { get; }

        /// <summary>The first number its effect is given, which its description shows as <c>{Amount}</c>; 0 for goods with none.</summary>
        long FirstArgument { get; }

        /// <summary>The second, which its description shows as <c>{Amount 2}</c>; 0 for goods with none.</summary>
        long SecondArgument { get; }

        /// <summary>The hash of its kind, one of those its own database declares, whose icon it shows; 0 for none.</summary>
        ulong Kind { get; }

        /// <summary>What one costs in a shop, before the game changes it; 0 for one no shop sells.</summary>
        uint Price { get; }

        /// <summary>What a shop gives for one, before the game changes it; 0 for one no shop takes.</summary>
        uint SellPrice { get; }
    }
}
