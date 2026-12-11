using System;
using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>
    /// Export All over four exports given out of order: the text, the items, refused for a problem, and the arenas and
    /// fields, which each write a script.
    /// </summary>
    internal sealed class WhenEverythingIsExported
    {
        private const string PROBLEM = "Potion has no kind";

        private List<string>         m_Log;
        private GameDataExportReport m_Report;

        [SetUp]
        public void SetUp()
        {
            m_Log = new List<string>();

            IGameDataExport[] exports =
            {
                new FakeExport(GameDataTabs.FIELDS, GameDataExportOrder.FIELDS, m_Log, Array.Empty<string>(), true, null),
                new FakeExport(GameDataTabs.TEXT, GameDataExportOrder.TEXT, m_Log, Array.Empty<string>(), false, null),
                new FakeExport(GameDataTabs.ITEMS, GameDataExportOrder.ITEMS, m_Log, new[] { PROBLEM }, false, null),
                new FakeExport(GameDataTabs.BATTLE_ARENAS, GameDataExportOrder.ARENAS, m_Log, Array.Empty<string>(), true, null)
            };

            GameDataExporter exporter = new GameDataExporter(new FakeScriptCompilation(m_Log));

            m_Report = exporter.Run(GameDataExports.Sort(exports), false);
        }

        [Test]
        public void ThenEachExportRunsInOrder()
        {
            CollectionAssert.AreEqual(new[] { GameDataTabs.TEXT, GameDataTabs.BATTLE_ARENAS, GameDataTabs.FIELDS }, m_Log.GetRange(0, 3));
        }

        [Test]
        public void ThenARefusedExportLetsTheRestRun()
        {
            GameDataExportResult items = m_Report.Results[1];

            Assert.AreEqual(GameDataTabs.ITEMS, items.Tab);
            CollectionAssert.AreEqual(new[] { PROBLEM }, items.Problems);
            Assert.AreEqual(1, m_Report.RefusedCount);
            CollectionAssert.Contains(m_Log, GameDataTabs.FIELDS);
        }

        [Test]
        public void ThenAWrittenScriptAsksForACompileAfterTheBundles()
        {
            Assert.AreEqual(4, m_Log.Count);
            Assert.AreEqual(FakeScriptCompilation.REQUESTED, m_Log[3]);
        }
    }
}
