using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using RPGFramework.Core.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>A player built while the text's build half throws, as a sheet it refuses makes it, before the items'.</summary>
    internal sealed class WhenABuildHalfThrows
    {
        private const string MESSAGE = "Two sheets are both named Status";

        private List<string> m_Log;
        private string[]     m_Refusals;

        [SetUp]
        public void SetUp()
        {
            m_Log = new List<string>();

            IGameDataExport[] exports =
            {
                new FakeExport(GameDataTabs.TEXT, GameDataExportOrder.TEXT, m_Log, Array.Empty<string>(), false, MESSAGE),
                new FakeExport(GameDataTabs.ITEMS, GameDataExportOrder.ITEMS, m_Log, Array.Empty<string>(), false, null)
            };

            LogAssert.Expect(LogType.Exception, new Regex(MESSAGE));

            m_Refusals = GameDataBuild.Refusals(exports, BuildTarget.StandaloneOSX, false);
        }

        [Test]
        public void ThenItRefusesTheBuildWithItsMessage()
        {
            CollectionAssert.AreEqual(new[] { $"{GameDataTabs.TEXT}: {MESSAGE}" }, m_Refusals);
        }

        [Test]
        public void ThenTheRestStillBuild()
        {
            CollectionAssert.AreEqual(new[] { GameDataTabs.ITEMS }, m_Log);
        }
    }
}
