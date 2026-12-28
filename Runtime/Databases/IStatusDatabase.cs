using System.Collections.Generic;
using UnityEngine;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// The game's statuses — poison, silence — by their names' hashes, as the file the Status Database's export wrote holds
    /// them. Core reads the file once, as the game starts, and keeps it, as a heal, a cast and a step each ask about a
    /// status at once and in any module. A game whose file holds none, or that has no file, has no statuses.
    /// </summary>
    public interface IStatusDatabase
    {
        /// <summary>Every status, in the database's order.</summary>
        IReadOnlyList<StatusDefinition> Statuses { get; }

        /// <summary>The status this name's hash names; false for one the game does not have, or has no longer.</summary>
        bool TryGetDefinition(ulong status, out StatusDefinition definition);

        /// <summary>The status's icon, made the first time it is asked for; null for a status with none, or one the game does not have.</summary>
        Sprite GetIcon(ulong status);
    }
}
