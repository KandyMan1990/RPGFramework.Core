using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// The categories and entries a codex file holds, each picture made from its PNG the first time it is asked for: an
    /// entry's kept until the codex is disposed of, a paragraph's until its entry's are let go.
    /// </summary>
    internal sealed class CodexDatabase : ICodexDatabase
    {
        private readonly string[]                  m_SheetNames;
        private readonly CodexCategoryDefinition[] m_Categories;
        private readonly CodexEntryDefinition[]    m_Entries;
        private readonly DeclaredIcons             m_Pictures;
        private readonly DeclaredIcons             m_ParagraphPictures;

        internal CodexDatabase(string[] sheetNames, CodexCategoryDefinition[] categories, CodexEntryDefinition[] entries, DeclaredIcons pictures,
                               DeclaredIcons paragraphPictures)
        {
            m_SheetNames        = sheetNames;
            m_Categories        = categories;
            m_Entries           = entries;
            m_Pictures          = pictures;
            m_ParagraphPictures = paragraphPictures;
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

        Sprite ICodexDatabase.GetPicture(CodexParagraph paragraph)
        {
            return paragraph.Picture == CodexParagraph.NO_PICTURE ? null : m_ParagraphPictures.GetIconAt(paragraph.Picture);
        }

        void ICodexDatabase.ReleasePictures(CodexEntryDefinition entry)
        {
            IReadOnlyList<CodexParagraph> paragraphs = entry.Paragraphs;

            for (int i = 0; i < paragraphs.Count; i++)
            {
                if (paragraphs[i].Picture != CodexParagraph.NO_PICTURE)
                {
                    m_ParagraphPictures.DestroyIconAt(paragraphs[i].Picture);
                }
            }
        }

        void IDisposable.Dispose()
        {
            m_Pictures.DestroyIcons();
            m_ParagraphPictures.DestroyIcons();
        }
    }
}
