using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The game's items, their kinds and their effects, as an author writes them. Never part of a build: its inspector's
    /// Export writes it to a file in StreamingAssets, which a player reads through
    /// <see cref="Databases.IItemDatabaseLoader" />, so a changed item or icon is a redeployed file. A project has one.
    /// </summary>
    [CreateAssetMenu(menuName = "RPG Framework/Core/Item Database", fileName = "Item Database")]
    internal sealed class ItemDatabaseAsset : ScriptableObject
    {
        internal const string KINDS   = nameof(m_Kinds);
        internal const string EFFECTS = nameof(m_Effects);
        internal const string ITEMS   = nameof(m_Items);

        [SerializeField, Tooltip("The kinds an item can be, in the order sorting puts them")]
        private ItemKindEntry[] m_Kinds = Array.Empty<ItemKindEntry>();

        [SerializeField, Tooltip("What items can do when used, each a name the game's code answers to, with its sound and what it reads from an item")]
        private ItemEffectEntry[] m_Effects = Array.Empty<ItemEffectEntry>();

        [SerializeField, Tooltip("The game's items, in the order sorting puts them within their kind")]
        private ItemEntry[] m_Items = Array.Empty<ItemEntry>();

        internal IReadOnlyList<ItemKindEntry> Kinds => m_Kinds;

        internal IReadOnlyList<ItemEffectEntry> Effects => m_Effects;

        internal IReadOnlyList<ItemEntry> Items => m_Items;
    }
}
