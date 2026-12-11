using System;
using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>Rebuild All over the arenas and the fields.</summary>
    internal sealed class WhenEverythingIsRebuilt
    {
        private FakeExport m_Arenas;
        private FakeExport m_Fields;

        [SetUp]
        public void SetUp()
        {
            List<string> log = new List<string>();

            m_Arenas = new FakeExport(GameDataTabs.BATTLE_ARENAS, GameDataExportOrder.ARENAS, log, Array.Empty<string>(), false, null);
            m_Fields = new FakeExport(GameDataTabs.FIELDS, GameDataExportOrder.FIELDS, log, Array.Empty<string>(), false, null);

            IGameDataExport[] exports  = { m_Arenas, m_Fields };
            GameDataExporter  exporter = new GameDataExporter(new FakeScriptCompilation(log));

            exporter.Run(exports, true);
        }

        [Test]
        public void ThenEachExportIsAskedToRebuild()
        {
            bool[] rebuilt = { m_Arenas.Rebuilt, m_Fields.Rebuilt };

            CollectionAssert.AreEqual(new[] { true, true }, rebuilt);
        }
    }
}
