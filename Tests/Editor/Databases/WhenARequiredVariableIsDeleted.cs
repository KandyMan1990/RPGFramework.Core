using NUnit.Framework;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Tests.Memory;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>Delete on Core's Money and a variable of the game's, chosen together.</summary>
    internal sealed class WhenARequiredVariableIsDeleted
    {
        private VariableMapAsset  m_Map;
        private FakeConfirmDialog m_Dialog;

        [SetUp]
        public void SetUp()
        {
            m_Map    = TestVariables.Map("a");
            m_Dialog = new FakeConfirmDialog(true);

            m_Map.Allocate(CoreVariables.MONEY, MemoryBank.Persistent, VariableWidth.UInt, 1, string.Empty, 0);

            EntryListView list = TestVariables.List(m_Map, m_Dialog);

            list.Choose(0, 1);
            list.Remove();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Map);
        }

        [Test]
        public void ThenItStays()
        {
            Assert.IsNotNull(MapAuthoring.Named(m_Map, CoreVariables.MONEY));
        }

        [Test]
        public void ThenTheOtherGoes()
        {
            Assert.IsNull(MapAuthoring.Named(m_Map, "a"));
        }

        [Test]
        public void ThenTheQuestionSaysSo()
        {
            StringAssert.Contains(CoreVariables.MONEY + " is required by RPGFramework.Core", m_Dialog.Message);
        }
    }
}
