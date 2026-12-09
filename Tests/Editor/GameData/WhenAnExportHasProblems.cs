using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Editor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.GameData
{
    internal sealed class WhenAnExportHasProblems
    {
        private const string PROBLEM = "An item has no name.";

        private ExportPanel m_Panel;

        [SetUp]
        public void SetUp()
        {
            List<string> log = new List<string>();

            m_Panel = new ExportPanel(null, new FakeExport("Items", 0, log, new[] { PROBLEM }, false, null), "Exported", "Stale", "Export", new FakeScriptCompilation(log));
        }

        [Test]
        public void ThenTheInspectorsExportIsDisabled()
        {
            Assert.IsFalse(m_Panel.CanExport);
        }

        [Test]
        public void ThenTheProblemShows()
        {
            Assert.AreEqual(PROBLEM, m_Panel.Q<HelpBox>().text);
        }
    }
}
