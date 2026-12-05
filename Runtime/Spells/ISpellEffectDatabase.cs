using System.Collections.Generic;

namespace RPGFramework.Core.Spells
{
    /// <summary>
    /// The game's spell effects, each the hash of a name its spell database declares to the code that does it. A game
    /// implements it and binds it in its global installer; Core binds one holding none unless the game has, so every spell
    /// but those naming Core's own effects is refused.
    /// </summary>
    public interface ISpellEffectDatabase
    {
        /// <summary>Each effect's name hash, to what casting a spell with that effect does.</summary>
        IReadOnlyDictionary<ulong, ISpellEffect> Effects { get; }
    }

    /// <summary>The spell effects of a game that has none: Core binds it unless the game's installer binds its own.</summary>
    internal sealed class NullSpellEffectDatabase : ISpellEffectDatabase
    {
        private readonly Dictionary<ulong, ISpellEffect> m_Effects;

        internal NullSpellEffectDatabase()
        {
            m_Effects = new Dictionary<ulong, ISpellEffect>();
        }

        IReadOnlyDictionary<ulong, ISpellEffect> ISpellEffectDatabase.Effects => m_Effects;
    }
}
