using System.Collections.Generic;

namespace RPGFramework.Core.Items
{
    /// <summary>
    /// The game's item effects, each the hash of a name its item database declares to the code that does it. A game
    /// implements it and binds it in its global installer; Core binds one holding none unless the game has, so every item
    /// is refused.
    /// </summary>
    public interface IItemEffectDatabase
    {
        /// <summary>Each effect's name hash, to what using an item with that effect does.</summary>
        IReadOnlyDictionary<ulong, IItemEffect> Effects { get; }
    }

    /// <summary>The effects of a game that has none: Core binds it unless the game's installer binds its own.</summary>
    internal sealed class NullItemEffectDatabase : IItemEffectDatabase
    {
        private readonly Dictionary<ulong, IItemEffect> m_Effects;

        internal NullItemEffectDatabase()
        {
            m_Effects = new Dictionary<ulong, IItemEffect>();
        }

        IReadOnlyDictionary<ulong, IItemEffect> IItemEffectDatabase.Effects => m_Effects;
    }
}
