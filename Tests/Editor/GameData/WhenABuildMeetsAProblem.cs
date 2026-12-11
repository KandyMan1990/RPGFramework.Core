using System;
using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Editor;
using UnityEditor;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>A player built while the item database has two problems, before the spells'.</summary>
    internal sealed class WhenABuildMeetsAProblem
    {
        private const string NO_NAME   = "Item 3 has no name";
        private const string NO_EFFECT = "Item 4 names no effect";

        private List<string> m_Log;
        private string[]     m_Refusals;

        [SetUp]
        public void SetUp()
        {
            m_Log = new List<string>();

            IGameDataExport[] exports =
            {
                new FakeExport(GameDataTabs.ITEMS, GameDataExportOrder.ITEMS, m_Log, new[] { NO_NAME, NO_EFFECT }, false, null),
                new FakeExport(GameDataTabs.SPELLS, GameDataExportOrder.SPELLS, m_Log, Array.Empty<string>(), false, null)
            };

            m_Refusals = GameDataBuild.Refusals(exports, BuildTarget.StandaloneOSX, false);
        }

        [Test]
        public void ThenEachProblemRefusesTheBuildUnderItsTab()
        {
            CollectionAssert.AreEqual(new[] { $"{GameDataTabs.ITEMS}: {NO_NAME}", $"{GameDataTabs.ITEMS}: {NO_EFFECT}" }, m_Refusals);
        }

        [Test]
        public void ThenOnlyTheRestBuild()
        {
            CollectionAssert.AreEqual(new[] { GameDataTabs.SPELLS }, m_Log);
        }
    }
}
