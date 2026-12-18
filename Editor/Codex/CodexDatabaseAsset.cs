using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The game's codex as an author writes it: its categories — a journal, a quest log, a bestiary — and its entries,
    /// each a title, a picture and paragraphs, its state an element of its category's Byte array in the variable map.
    /// Never part of a build: its inspector's Export writes it to a file in StreamingAssets, which a player reads through
    /// <see cref="Databases.ICodexDatabaseLoader" />, so a changed entry or picture is a redeployed file. A project has one.
    /// </summary>
    [CreateAssetMenu(menuName = "RPG Framework/Core/Codex Database", fileName = "Codex Database")]
    internal sealed class CodexDatabaseAsset : ScriptableObject
    {
        internal const string CATEGORIES = nameof(m_Categories);
        internal const string ENTRIES    = nameof(m_Entries);

        [SerializeField, Tooltip("The categories the entries are listed in, each with the array its entries' states are kept in and what each state is called")]
        private CodexCategoryEntry[] m_Categories = Array.Empty<CodexCategoryEntry>();

        [SerializeField, Tooltip("The codex's entries, in the order their categories list them")]
        private CodexEntry[] m_Entries = Array.Empty<CodexEntry>();

        internal IReadOnlyList<CodexCategoryEntry> Categories => m_Categories;

        internal IReadOnlyList<CodexEntry> Entries => m_Entries;
    }
}
