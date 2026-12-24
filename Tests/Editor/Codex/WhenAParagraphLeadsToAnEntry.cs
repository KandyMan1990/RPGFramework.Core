using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Hashing;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Codex
{
    /// <summary>The usual codex's Arrival leading to the OldLetter in words of its own, then to the Slime with none, exported.</summary>
    internal sealed class WhenAParagraphLeadsToAnEntry
    {
        private const string LETTER_LINK = "Journal/ReadTheLetter";

        private const int OWN_TEXT = 1;
        private const int NO_TEXT  = 2;

        private CodexDatabaseAsset   m_Asset;
        private ICodexDatabase       m_Database;
        private CodexEntryDefinition m_Arrival;

        [SetUp]
        public void SetUp()
        {
            m_Asset = CodexAuthoring.Usual();

            CodexAuthoring.AddLink(m_Asset, CodexAuthoring.ARRIVAL, LETTER_LINK, CodexAuthoring.OLD_LETTER);
            CodexAuthoring.AddLink(m_Asset, CodexAuthoring.ARRIVAL, string.Empty, CodexAuthoring.SLIME);

            m_Database = CodexAuthoring.Exported(m_Asset);
            m_Arrival  = CodexAuthoring.Entry(m_Database, CodexAuthoring.ARRIVAL);
        }

        [TearDown]
        public void TearDown()
        {
            m_Database.Dispose();
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenItCanBeExported()
        {
            Assert.That(CodexExport.Problems(m_Asset, CodexAuthoring.Map(), new Tooling.EveryKey()), Is.Empty);
        }

        [Test]
        public void ThenItNamesTheEntry()
        {
            Assert.That(m_Arrival.Paragraphs[OWN_TEXT].LeadsTo, Is.EqualTo(Fnv1a64.Hash(CodexAuthoring.OLD_LETTER)));
        }

        [Test]
        public void ThenItShowsItsOwnText()
        {
            Assert.That(m_Arrival.Paragraphs[OWN_TEXT].TextKey, Is.EqualTo(Fnv1a64.Hash(LETTER_LINK)));
        }

        [Test]
        public void ThenWithNoTextItShowsTheEntrysTitle()
        {
            CodexEntryDefinition slime = CodexAuthoring.Entry(m_Database, CodexAuthoring.SLIME);

            Assert.That(m_Arrival.Paragraphs[NO_TEXT].TextKey, Is.EqualTo(slime.TitleKey));
        }

        [Test]
        public void ThenAnyOtherParagraphLeadsNowhere()
        {
            Assert.That(m_Arrival.Paragraphs[0].LeadsTo, Is.EqualTo(0UL));
        }

        [Test]
        public void ThenDeletingTheEntryNamesTheParagraph()
        {
            IEntryList entries  = new CodexEntries(new SerializedObject(m_Asset));
            int        slime    = entries.Count - 1;
            string     question = entries.RemovalQuestion(new[] { slime });

            Assert.That(question, Does.EndWith("Slime is named by Arrival's paragraph 3\n"));
        }
    }
}
