using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The game's spells and their effects, as an author writes them. Never part of a build: its inspector's Export
    /// writes it to a file in StreamingAssets, which a player reads through <see cref="Databases.ISpellDatabaseLoader" />,
    /// so a changed spell is a redeployed file. A project has one, or none where it has no magic.
    /// </summary>
    [CreateAssetMenu(menuName = "RPG Framework/Core/Spell Database", fileName = "Spell Database")]
    internal sealed class SpellDatabaseAsset : ScriptableObject
    {
        internal const string EFFECTS = nameof(m_Effects);
        internal const string SPELLS  = nameof(m_Spells);

        [SerializeField, Tooltip("What spells can do when cast, each a name the game's code answers to, with its sound and what it reads from a spell")]
        private EffectEntry[] m_Effects = Array.Empty<EffectEntry>();

        [SerializeField, Tooltip("The game's spells, in the order the menus list them")]
        private SpellEntry[] m_Spells = Array.Empty<SpellEntry>();

        internal IReadOnlyList<EffectEntry> Effects => m_Effects;

        internal IReadOnlyList<SpellEntry> Spells => m_Spells;
    }
}
