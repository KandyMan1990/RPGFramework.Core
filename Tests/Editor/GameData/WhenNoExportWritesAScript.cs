using System;
using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>Export All over exports that write only files and bundles.</summary>
    internal sealed class WhenNoExportWritesAScript
    {
        private List<string> m_Log;

        [SetUp]
        public void SetUp()
        {
            m_Log = new List<string>();

            IGameDataExport[] exports =
            {
                new FakeExport(GameDataTabs.ITEMS, GameDataExportOrder.ITEMS, m_Log, Array.Empty<string>(), false, null),
                new FakeExport(GameDataTabs.MUSIC, GameDataExportOrder.MUSIC, m_Log, Array.Empty<string>(), false, null)
            };

            new GameDataExporter(new FakeScriptCompilation(m_Log)).Run(exports, false);
        }

        [Test]
        public void ThenNoCompileIsAskedFor()
        {
            CollectionAssert.DoesNotContain(m_Log, FakeScriptCompilation.REQUESTED);
        }
    }
}
