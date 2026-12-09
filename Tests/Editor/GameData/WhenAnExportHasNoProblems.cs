using System;
using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.GameData
{
    internal sealed class WhenAnExportHasNoProblems
    {
        private ExportPanel m_Panel;

        [SetUp]
        public void SetUp()
        {
            List<string> log = new List<string>();

            m_Panel = new ExportPanel(null, new FakeExport("Items", 0, log, Array.Empty<string>(), false, null), "Exported", "Stale", "Export", new FakeScriptCompilation(log));
        }

        [Test]
        public void ThenTheInspectorsExportIsEnabled()
        {
            Assert.IsTrue(m_Panel.CanExport);
        }
    }
}
