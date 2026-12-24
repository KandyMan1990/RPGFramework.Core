using NUnit.Framework;
using RPGFramework.Core.Editor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Codex
{
    /// <summary>The usual codex's Arrival given a link that cannot be followed, each test in one way.</summary>
    internal sealed class WhenAParagraphLeadsNowhere
    {
        private CodexDatabaseAsset m_Asset;

        [SetUp]
        public void SetUp()
        {
            m_Asset = CodexAuthoring.Usual();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenAnEntryTheCodexLacksIsRefused()
        {
            CodexAuthoring.AddLink(m_Asset, CodexAuthoring.ARRIVAL, string.Empty, "Dragon");

            Assert.That(Problems(), Is.EqualTo(new[] { "Arrival's paragraph 2 leads to 'Dragon', which is not an entry of the codex" }));
        }

        [Test]
        public void ThenTheEntryItselfIsRefused()
        {
            CodexAuthoring.AddLink(m_Asset, CodexAuthoring.ARRIVAL, string.Empty, CodexAuthoring.ARRIVAL);

            Assert.That(Problems(), Is.EqualTo(new[] { "Arrival's paragraph 2 leads to Arrival itself" }));
        }

        private string[] Problems() => CodexExport.Problems(m_Asset, CodexAuthoring.Map(), new Tooling.EveryKey());
    }
}
