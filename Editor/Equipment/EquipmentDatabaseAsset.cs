using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The game's equipment — the kinds of piece, the slots a member wears them in and the pieces — as an author writes
    /// it. Never part of a build: its inspector's Export writes it to a file in StreamingAssets, which a player reads
    /// through <see cref="Databases.IEquipmentDatabaseLoader" />, so a changed piece is a redeployed file. A project has
    /// one, or none where nothing is worn.
    /// </summary>
    [CreateAssetMenu(menuName = "RPG Framework/Core/Equipment Database", fileName = "Equipment Database")]
    internal sealed class EquipmentDatabaseAsset : ScriptableObject
    {
        internal const string KINDS  = nameof(m_Kinds);
        internal const string SLOTS  = nameof(m_Slots);
        internal const string PIECES = nameof(m_Pieces);

        [SerializeField, Tooltip("The kinds a piece can be — Sword, Armour, Accessory — each with the icon its pieces show")]
        private KindEntry[] m_Kinds = Array.Empty<KindEntry>();

        [SerializeField, Tooltip("The slots every member wears equipment in, in order: slot i is element i of a roster record's Equipment")]
        private EquipSlotEntry[] m_Slots = Array.Empty<EquipSlotEntry>();

        [SerializeField, Tooltip("The game's pieces of equipment")]
        private EquipmentEntry[] m_Pieces = Array.Empty<EquipmentEntry>();

        internal IReadOnlyList<KindEntry> Kinds => m_Kinds;

        internal IReadOnlyList<EquipSlotEntry> Slots => m_Slots;

        internal IReadOnlyList<EquipmentEntry> Pieces => m_Pieces;
    }
}
