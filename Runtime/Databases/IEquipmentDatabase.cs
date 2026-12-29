using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// The game's equipment — the slots a member wears it in, and the pieces, by their names' hashes — as the file the
    /// Equipment Database's export wrote holds it. Loaded through <see cref="IEquipmentDatabaseLoader" /> by whatever shows
    /// or changes what members wear, and disposed of once it is done with them, which destroys the icons it made. What a
    /// piece gives its wearer is the game's own, keyed by the same hash.
    /// </summary>
    public interface IEquipmentDatabase : IDisposable
    {
        /// <summary>The sheets the slots' and pieces' keys are in, by their names' hashes, for whatever shows their text to load.</summary>
        ulong[] Sheets { get; }

        /// <summary>The slots a member wears equipment in, in order: slot <c>i</c> is element <c>i</c> of a member's equipment.</summary>
        IReadOnlyList<EquipSlotDefinition> Slots { get; }

        /// <summary>The piece this name's hash names; false for one the game does not have.</summary>
        bool TryGetDefinition(ulong piece, out EquipmentDefinition definition);

        /// <summary>
        /// The icon the pieces of a kind show, made the first time it is asked for; null for a kind with none, or one the
        /// database does not declare.
        /// </summary>
        Sprite GetKindIcon(ulong kind);
    }
}
