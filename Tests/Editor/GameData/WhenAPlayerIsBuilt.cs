using System;
using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Editor;
using UnityEditor;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>A player built for the web, the project's exports found out of order and none refusing it.</summary>
    internal sealed class WhenAPlayerIsBuilt
    {
        private List<string> m_Log;
        private FakeExport   m_Text;
        private FakeExport   m_Items;
        private FakeExport   m_Fields;
        private string[]     m_Refusals;

        [SetUp]
        public void SetUp()
        {
            m_Log    = new List<string>();
            m_Fields = new FakeExport(GameDataTabs.FIELDS, GameDataExportOrder.FIELDS, m_Log, Array.Empty<string>(), false, null);
            m_Text   = new FakeExport(GameDataTabs.TEXT, GameDataExportOrder.TEXT, m_Log, Array.Empty<string>(), false, null);
            m_Items  = new FakeExport(GameDataTabs.ITEMS, GameDataExportOrder.ITEMS, m_Log, Array.Empty<string>(), false, null);

            IGameDataExport[] found   = { m_Fields, m_Text, m_Items };
            IGameDataExport[] ordered = GameDataExports.Sort(found);

            m_Refusals = GameDataBuild.Refusals(ordered, BuildTarget.WebGL, false);
        }

        [Test]
        public void ThenEachBuildHalfRunsInExportAllsOrder()
        {
            CollectionAssert.AreEqual(new[] { GameDataTabs.TEXT, GameDataTabs.ITEMS, GameDataTabs.FIELDS }, m_Log);
        }

        [Test]
        public void ThenEachIsGivenTheBuildsPlatform()
        {
            BuildTarget[] platforms = { m_Text.Platform, m_Items.Platform, m_Fields.Platform };

            CollectionAssert.AreEqual(new[] { BuildTarget.WebGL, BuildTarget.WebGL, BuildTarget.WebGL }, platforms);
        }

        [Test]
        public void ThenNoneIsAskedToRebuild()
        {
            bool[] rebuilt = { m_Text.Rebuilt, m_Items.Rebuilt, m_Fields.Rebuilt };

            CollectionAssert.AreEqual(new[] { false, false, false }, rebuilt);
        }

        [Test]
        public void ThenNothingRefusesIt()
        {
            CollectionAssert.IsEmpty(m_Refusals);
        }
    }
}
