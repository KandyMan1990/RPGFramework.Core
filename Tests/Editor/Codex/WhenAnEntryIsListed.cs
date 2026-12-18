using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Codex
{
    /// <summary>The usual codex's Slime, listed from state 1, its habits from state 2, exported.</summary>
    internal sealed class WhenAnEntryIsListed
    {
        private CodexDatabaseAsset   m_Asset;
        private ICodexDatabase       m_Database;
        private CodexEntryDefinition m_Slime;

        [SetUp]
        public void SetUp()
        {
            m_Asset    = CodexAuthoring.Usual();
            m_Database = CodexAuthoring.Exported(m_Asset);
            m_Slime    = CodexAuthoring.Entry(m_Database, CodexAuthoring.SLIME);
        }

        [TearDown]
        public void TearDown()
        {
            m_Database.Dispose();
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenItIsListedFromItsState()
        {
            Assert.That(new[] { m_Slime.IsListed(0), m_Slime.IsListed(1), m_Slime.IsListed(2) }, Is.EqualTo(new[] { false, true, true }));
        }

        [Test]
        public void ThenAParagraphShowsWithinItsRange()
        {
            CodexParagraph habits = m_Slime.Paragraphs[1];

            Assert.That(new[] { habits.Shows(1), habits.Shows(2), habits.Shows(255) }, Is.EqualTo(new[] { false, true, true }));
        }

        [Test]
        public void ThenAParagraphWithNoRangeShowsAtEveryState()
        {
            CodexParagraph lives = m_Slime.Paragraphs[0];

            Assert.That(new[] { lives.Shows(0), lives.Shows(1), lives.Shows(255) }, Is.EqualTo(new[] { false, true, true }));
        }
    }
}
