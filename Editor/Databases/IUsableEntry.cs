using RPGFramework.Core.Databases;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// An entry of a database, used through one of the effects the database declares — an item, a spell — as an author
    /// writes it: what the export checks and writes of any such entry.
    /// </summary>
    internal interface IUsableEntry
    {
        /// <summary>What scripts and the variable map name the entry by.</summary>
        string Name { get; }

        /// <summary>The key of the entry's name as the player reads it, <c>Sheet/Key</c>; empty for none.</summary>
        string NameKey { get; }

        /// <summary>The key of what the entry does, as the menus' help line shows it; empty for none.</summary>
        string DescriptionKey { get; }

        /// <summary>Whether the menu can use the entry.</summary>
        bool UsableInMenu { get; }

        /// <summary>Whether a battle can use the entry.</summary>
        bool UsableInBattle { get; }

        /// <summary>The effect using the entry has, one of the database's; empty for none.</summary>
        string Effect { get; }

        /// <summary>Whom the entry is used on.</summary>
        ItemTarget Target { get; }

        /// <summary>Whether choosing whom starts on the first member the entry would change.</summary>
        bool FindsTarget { get; }

        /// <summary>The first thing the effect reads.</summary>
        EffectArgument FirstArgument { get; }

        /// <summary>The second thing the effect reads.</summary>
        EffectArgument SecondArgument { get; }
    }
}
