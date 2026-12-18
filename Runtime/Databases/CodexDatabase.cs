using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPGFramework.Core.Databases
{
    /// <summary>The categories and entries a codex file holds, each entry's picture made from its PNG the first time it is asked for.</summary>
    internal sealed class CodexDatabase : ICodexDatabase
    {
        private readonly string[]                  m_SheetNames;
        private readonly CodexCategoryDefinition[] m_Categories;
        private readonly CodexEntryDefinition[]    m_Entries;
        private readonly DeclaredIcons             m_Pictures;

        internal CodexDatabase(string[] sheetNames, CodexCategoryDefinition[] categories, CodexEntryDefinition[] entries, DeclaredIcons pictures)
        {
            m_SheetNames = sheetNames;
            m_Categories = categories;
            m_Entries    = entries;
            m_Pictures   = pictures;
        }

        string[] ICodexDatabase.SheetNames => m_SheetNames;

        IReadOnlyList<CodexEntryDefinition> ICodexDatabase.Entries => m_Entries;

        CodexCategoryDefinition ICodexDatabase.GetCategory(ulong category)
        {
            for (int i = 0; i < m_Categories.Length; i++)
            {
                if (m_Categories[i].Category == category)
                {
                    return m_Categories[i];
                }
            }

            return null;
        }

        Sprite ICodexDatabase.GetPicture(ulong entry)
        {
            return m_Pictures.GetIcon(entry);
        }

        void IDisposable.Dispose()
        {
            m_Pictures.DestroyIcons();
        }
    }
}
