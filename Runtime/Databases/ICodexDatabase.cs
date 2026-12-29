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
        /// <summary>The sheets the codex's keys are in, by their names' hashes, for whatever shows its text to load.</summary>
        ulong[] Sheets { get; }

        /// <summary>Every entry, in the order its category lists them.</summary>
        IReadOnlyList<CodexEntryDefinition> Entries { get; }

        /// <summary>The category this name's hash names, as each entry's names one the codex declares.</summary>
        CodexCategoryDefinition GetCategory(ulong category);

        /// <summary>The entry's picture, made the first time it is asked for; null for an entry with none, or one the codex does not have.</summary>
        Sprite GetPicture(ulong entry);

        /// <summary>
        /// The picture a paragraph shows above its text, made the first time it is asked for; null for one with none. As
        /// large as a page, so whatever shows an entry lets go of them with <see cref="ReleasePictures" /> once it is left.
        /// </summary>
        Sprite GetPicture(CodexParagraph paragraph);

        /// <summary>
        /// Destroys the pictures made for an entry's paragraphs, which are made again if they are next asked for. Called
        /// before the next entry's are asked for, as two entries' paragraphs may show the same one.
        /// </summary>
        void ReleasePictures(CodexEntryDefinition entry);
    }
}
