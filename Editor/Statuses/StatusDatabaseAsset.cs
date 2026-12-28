using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The game's statuses as an author writes them. Never part of a build: its inspector's Export writes them to a file in
    /// StreamingAssets, which Core reads as the game starts, so a changed status is a redeployed file. A project has one, or
    /// none where no one is ever poisoned.
    /// </summary>
    [CreateAssetMenu(menuName = "RPG Framework/Core/Status Database", fileName = "Status Database")]
    internal sealed class StatusDatabaseAsset : ScriptableObject
    {
        internal const string STATUSES = nameof(m_Statuses);

        [SerializeField, Tooltip("The game's statuses, in the order the menus show them")]
        private StatusEntry[] m_Statuses = Array.Empty<StatusEntry>();

        internal IReadOnlyList<StatusEntry> Statuses => m_Statuses;
    }
}
