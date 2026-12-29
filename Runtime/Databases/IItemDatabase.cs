using System;
using UnityEngine;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// The game's items and their kinds, by their names' hashes, as the file the Item Database's export wrote holds them.
    /// Loaded through <see cref="IItemDatabaseLoader" /> by whatever shows or uses items, and disposed of once it is done
    /// with them, which destroys the icons it made. What else a game knows of an item is a database of its own, keyed by
    /// the same hash.
    /// </summary>
    public interface IItemDatabase : IDisposable
    {
        /// <summary>The sheets the items' keys are in, by their names' hashes, for whatever shows their text to load.</summary>
        ulong[] Sheets { get; }

        /// <summary>The item this name's hash names; false for one the game does not have.</summary>
        bool TryGetDefinition(ulong item, out ItemDefinition definition);

        /// <summary>
        /// The icon the items of a kind show, made the first time it is asked for; null for a kind with none, or one the
        /// database does not declare.
        /// </summary>
        Sprite GetKindIcon(ulong kind);

        /// <summary>
        /// The name hash of the sound an effect plays as it takes effect; 0 for one that plays none of its own, or one the
        /// database does not declare.
        /// </summary>
        ulong GetEffectSound(ulong effect);
    }
}
