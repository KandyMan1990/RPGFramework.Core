namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// The game's spells, by their names' hashes, as the file the Spell Database's export wrote holds them. Loaded
    /// through <see cref="ISpellDatabaseLoader" /> by whatever lists or casts spells, and let go once it is done with
    /// them. What else a game knows of a spell — what casting it costs, who can learn it — is the game's own, keyed by
    /// the same hash.
    /// </summary>
    public interface ISpellDatabase
    {
        /// <summary>The sheets the spells' keys are in, by their names' hashes, for whatever shows their text to load.</summary>
        ulong[] Sheets { get; }

        /// <summary>The spell this name's hash names; false for one the game does not have.</summary>
        bool TryGetDefinition(ulong spell, out SpellDefinition definition);

        /// <summary>
        /// The name hash of the sound an effect plays as it takes effect; 0 for one that plays none of its own, or one the
        /// database does not declare.
        /// </summary>
        ulong GetEffectSound(ulong effect);
    }
}
