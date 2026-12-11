using System;
using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Editor;
using UnityEditor;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>A player built with Unity's Clean Build, over the arenas and the fields.</summary>
    internal sealed class WhenAPlayerIsBuiltClean
    {
        private FakeExport m_Arenas;
        private FakeExport m_Fields;

        [SetUp]
        public void SetUp()
        {
            List<string> log = new List<string>();

            m_Arenas = new FakeExport(GameDataTabs.BATTLE_ARENAS, GameDataExportOrder.ARENAS, log, Array.Empty<string>(), false, null);
            m_Fields = new FakeExport(GameDataTabs.FIELDS, GameDataExportOrder.FIELDS, log, Array.Empty<string>(), false, null);

            IGameDataExport[] exports = { m_Arenas, m_Fields };

            GameDataBuild.Refusals(exports, BuildTarget.StandaloneOSX, true);
        }

        [Test]
        public void ThenEachBuildHalfIsAskedToRebuild()
        {
            bool[] rebuilt = { m_Arenas.Rebuilt, m_Fields.Rebuilt };

            CollectionAssert.AreEqual(new[] { true, true }, rebuilt);
        }
    }
}
