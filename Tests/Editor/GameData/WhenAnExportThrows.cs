using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using RPGFramework.Core.Editor;
using UnityEngine;
using UnityEngine.TestTools;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>Export All where the text's export throws, as a sheet it refuses makes it, before the items'.</summary>
    internal sealed class WhenAnExportThrows
    {
        private const string MESSAGE = "Two sheets are both named Menu";

        private List<string>         m_Log;
        private GameDataExportReport m_Report;

        [SetUp]
        public void SetUp()
        {
            m_Log = new List<string>();

            IGameDataExport[] exports =
            {
                new FakeExport(GameDataTabs.TEXT, GameDataExportOrder.TEXT, m_Log, Array.Empty<string>(), false, MESSAGE),
                new FakeExport(GameDataTabs.ITEMS, GameDataExportOrder.ITEMS, m_Log, Array.Empty<string>(), false, null)
            };

            GameDataExporter exporter = new GameDataExporter(new FakeScriptCompilation(m_Log));

            LogAssert.Expect(LogType.Exception, new Regex(MESSAGE));

            m_Report = exporter.Run(exports, false);
        }

        [Test]
        public void ThenItIsRefusedWithItsMessage()
        {
            CollectionAssert.AreEqual(new[] { MESSAGE }, m_Report.Results[0].Problems);
        }

        [Test]
        public void ThenTheRestStillRun()
        {
            CollectionAssert.AreEqual(new[] { GameDataTabs.ITEMS }, m_Log);
        }
    }
}
