using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// The game's codex — its categories, and its entries in the order they are listed — by their names' hashes, as the
    /// file the Codex Database's export wrote holds it. Loaded through <see cref="ICodexDatabaseLoader" /> by whatever
    /// shows or unlocks entries, and disposed of once it is done with them, which destroys the pictures it made.
    /// </summary>
    public interface ICodexDatabase : IDisposable
    {
        /// <summary>The sheets the codex's keys are in, for whatever shows its text to load.</summary>
        string[] SheetNames { get; }

        /// <summary>Every entry, in the order its category lists them.</summary>
        IReadOnlyList<CodexEntryDefinition> Entries { get; }

        /// <summary>The category this name's hash names; false for one the codex does not declare.</summary>
        bool TryGetCategory(ulong category, out CodexCategoryDefinition definition);

        /// <summary>The entry this name's hash names; false for one the codex does not have.</summary>
        bool TryGetEntry(ulong entry, out CodexEntryDefinition definition);

        /// <summary>The entry's picture, made the first time it is asked for; null for an entry with none, or one the codex does not have.</summary>
        Sprite GetPicture(ulong entry);
    }
}
