using NUnit.Framework;
using RPGFramework.Core.Editor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Codex
{
    /// <summary>The usual codex given an entry of its Journal called Quests, as another of its categories is.</summary>
    internal sealed class WhenAnEntryIsNamedAsACategoryIs
    {
        private CodexDatabaseAsset m_Asset;

        [SetUp]
        public void SetUp()
        {
            m_Asset = CodexAuthoring.Usual();

            CodexAuthoring.AddEntry(m_Asset, CodexAuthoring.QUESTS, CodexAuthoring.JOURNAL, 1, 1);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenItIsRefused()
        {
            string[] problems = CodexExport.Problems(m_Asset, CodexAuthoring.Map(), new Tooling.EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Quests is the name of both an entry and a category, where opening the codex at Quests could mean either" }));
        }
    }
}
