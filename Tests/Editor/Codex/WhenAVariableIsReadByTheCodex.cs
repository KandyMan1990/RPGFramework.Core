using NUnit.Framework;
using RPGFramework.Core.Editor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Codex
{
    /// <summary>The usual codex asked what reads the Bestiary's array, and a variable it does not name.</summary>
    internal sealed class WhenAVariableIsReadByTheCodex
    {
        private CodexDatabaseAsset m_Asset;
        private IVariableReaders   m_Readers;

        [SetUp]
        public void SetUp()
        {
            m_Asset   = CodexAuthoring.Usual();
            m_Readers = new CodexVariableReaders(new[] { m_Asset });
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenDeletingItListsTheCategory()
        {
            Assert.That(m_Readers.ReadersOf(null, CodexAuthoring.BESTIARY_ARRAY, 1), Is.EqualTo(new[] { "the codex's category Bestiary" }));
        }

        [Test]
        public void ThenDeletingWhatHasBeenReadListsItToo()
        {
            CodexAuthoring.SetCategoryString(m_Asset, CodexAuthoring.QUESTS, CodexCategoryEntry.READ_IN, CodexAuthoring.QUESTS_READ);

            string[] readers = { "the codex's category Quests, for what has been read" };

            Assert.That(m_Readers.ReadersOf(null, CodexAuthoring.QUESTS_READ, 1), Is.EqualTo(readers));
        }

        [Test]
        public void ThenAnotherVariableIsReadByNothing()
        {
            Assert.That(m_Readers.ReadersOf(null, "Money", 1), Is.Empty);
        }
    }
}
