using System;
using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>The Items tab's Export, among the exports of three tabs.</summary>
    internal sealed class WhenATabIsExported
    {
        private List<string> m_Log;

        [SetUp]
        public void SetUp()
        {
            m_Log = new List<string>();

            IGameDataExport[] exports =
            {
                new FakeExport(GameDataTabs.TEXT, GameDataExportOrder.TEXT, m_Log, Array.Empty<string>(), false, null),
                new FakeExport(GameDataTabs.ITEMS, GameDataExportOrder.ITEMS, m_Log, Array.Empty<string>(), false, null),
                new FakeExport(GameDataTabs.FIELDS, GameDataExportOrder.FIELDS, m_Log, Array.Empty<string>(), true, null)
            };

            new GameDataExporter(new FakeScriptCompilation(m_Log)).Run(GameDataExports.OfTab(exports, GameDataTabs.ITEMS), false);
        }

        [Test]
        public void ThenOnlyItsExportsRun()
        {
            CollectionAssert.AreEqual(new[] { GameDataTabs.ITEMS }, m_Log);
        }
    }
}
