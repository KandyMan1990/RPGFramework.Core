using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using UnityEngine;

namespace RPGFramework.Core.Tests.Codex
{
    /// <summary>The usual codex's Arrival given a second paragraph, shown once the shop is open and the bridge mended.</summary>
    internal sealed class WhenAParagraphIsShownByAFlag
    {
        private const string SHOP_OPEN     = "ShopOpen";
        private const string BRIDGE_MENDED = "BridgeMended";
        private const string SCRATCH       = "Scratch";

        private CodexDatabaseAsset m_Asset;
        private TestVariableMap    m_Map;

        [SetUp]
        public void SetUp()
        {
            m_Asset = CodexAuthoring.Usual();
            m_Map   = CodexAuthoring.Map().Add(SHOP_OPEN,     MemoryBank.Persistent, VariableWidth.Bool, 40, 0)
                                          .Add(BRIDGE_MENDED, MemoryBank.Session,    VariableWidth.Bool, 0,  0)
                                          .Add(SCRATCH,       MemoryBank.Temp,       VariableWidth.Bool, 0,  0);

            CodexAuthoring.AddParagraph(m_Asset, CodexAuthoring.ARRIVAL, "Journal/ArrivalMore", 0, 0);
            CodexAuthoring.SetShownWhen(m_Asset, CodexAuthoring.ARRIVAL, SHOP_OPEN, BRIDGE_MENDED);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenItCanBeExported()
        {
            Assert.That(Problems(), Is.Empty);
        }

        [Test]
        public void ThenItNamesTheFlags()
        {
            using ICodexDatabase database = CodexAuthoring.Exported(m_Asset);

            Assert.That(CodexAuthoring.Entry(database, CodexAuthoring.ARRIVAL).Paragraphs[1].ShownWhen, Is.EqualTo(new[] { SHOP_OPEN, BRIDGE_MENDED }));
        }

        [Test]
        public void ThenAParagraphWithNoneNamesNone()
        {
            using ICodexDatabase database = CodexAuthoring.Exported(m_Asset);

            Assert.That(CodexAuthoring.Entry(database, CodexAuthoring.ARRIVAL).Paragraphs[0].ShownWhen, Is.Empty);
        }

        [Test]
        public void ThenAnythingButABoolIsRefused()
        {
            CodexAuthoring.SetShownWhen(m_Asset, CodexAuthoring.ARRIVAL, CodexAuthoring.JOURNAL_ARRAY);

            Assert.That(Problems(), Is.EqualTo(new[] { "Arrival's paragraph 2 is shown when CodexJournal holds, which is not a single Bool of the variable map outside Temp" }));
        }

        [Test]
        public void ThenATempBoolIsRefused()
        {
            CodexAuthoring.SetShownWhen(m_Asset, CodexAuthoring.ARRIVAL, SCRATCH);

            Assert.That(Problems(), Is.EqualTo(new[] { "Arrival's paragraph 2 is shown when Scratch holds, which is not a single Bool of the variable map outside Temp" }));
        }

        [Test]
        public void ThenARowLeftAtNoneIsRefused()
        {
            CodexAuthoring.SetShownWhen(m_Asset, CodexAuthoring.ARRIVAL, string.Empty);

            Assert.That(Problems(), Is.EqualTo(new[] { "Arrival's paragraph 2 is shown when nothing holds, a row of its Shown When left at None" }));
        }

        [Test]
        public void ThenDeletingTheFlagNamesTheParagraph()
        {
            IVariableReaders readers = new CodexVariableReaders(new[] { m_Asset });

            Assert.That(readers.ReadersOf(null, SHOP_OPEN, 1), Is.EqualTo(new[] { "the codex's Arrival, in paragraph 2" }));
        }

        private string[] Problems() => CodexExport.Problems(m_Asset, m_Map, new Tooling.EveryKey());
    }
}
