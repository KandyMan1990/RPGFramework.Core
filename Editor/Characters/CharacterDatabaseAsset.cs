using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The game's characters as an author writes them. Never part of a build: its inspector's Export writes them to a file
    /// in StreamingAssets, their names and classes read as the game starts and their portraits by the menus. A project has
    /// one; the Variable Map offers its names for each <see cref="Memory.CoreVariables.ROSTER" /> record's character.
    /// </summary>
    [CreateAssetMenu(menuName = "RPG Framework/Core/Character Database", fileName = "Character Database")]
    internal sealed class CharacterDatabaseAsset : ScriptableObject
    {
        internal const string CHARACTERS = nameof(m_Characters);

        [SerializeField, Tooltip("The game's characters: anyone who can join the party, or be named")]
        private CharacterEntry[] m_Characters = Array.Empty<CharacterEntry>();

        internal IReadOnlyList<CharacterEntry> Characters => m_Characters;
    }
}
