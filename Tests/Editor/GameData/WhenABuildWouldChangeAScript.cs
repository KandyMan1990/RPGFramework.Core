using System;
using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Editor;
using UnityEditor;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>A player built while the arenas' script would change, which a build cannot compile, before the fields'.</summary>
    internal sealed class WhenABuildWouldChangeAScript
    {
        private List<string> m_Log;
        private string[]     m_Refusals;

        [SetUp]
        public void SetUp()
        {
            m_Log = new List<string>();

            IGameDataExport[] exports =
            {
                new FakeExport(GameDataTabs.BATTLE_ARENAS, GameDataExportOrder.ARENAS, m_Log, Array.Empty<string>(), true, null),
                new FakeExport(GameDataTabs.FIELDS, GameDataExportOrder.FIELDS, m_Log, Array.Empty<string>(), false, null)
            };

            m_Refusals = GameDataBuild.Refusals(exports, BuildTarget.StandaloneOSX, false);
        }

        [Test]
        public void ThenItRefusesTheBuildUnderItsTab()
        {
            CollectionAssert.AreEqual(new[] { $"{GameDataTabs.BATTLE_ARENAS}: {FakeExport.SCRIPT_WOULD_CHANGE}" }, m_Refusals);
        }

        [Test]
        public void ThenTheRestStillBuild()
        {
            CollectionAssert.AreEqual(new[] { GameDataTabs.BATTLE_ARENAS, GameDataTabs.FIELDS }, m_Log);
        }
    }
}
