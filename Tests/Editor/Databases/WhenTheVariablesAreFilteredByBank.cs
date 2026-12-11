using NUnit.Framework;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>The Variable Map's list showing Persistent alone, a Session variable between two Persistent ones.</summary>
    internal sealed class WhenTheVariablesAreFilteredByBank
    {
        private VariableMapAsset m_Map;
        private ListView         m_Rows;

        [SetUp]
        public void SetUp()
        {
            m_Map = TestVariables.Map("a");

            m_Map.Allocate("x", MemoryBank.Session, VariableWidth.Byte, 1, string.Empty, 0);
            m_Map.Allocate("b", MemoryBank.Persistent, VariableWidth.Byte, 1, string.Empty, 0);

            EntryListView list = TestVariables.List(m_Map, new FakeConfirmDialog(true));

            list.Filter(TestVariables.Choice(MemoryBank.Persistent));

            m_Rows = list.Q<ListView>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Map);
        }

        [Test]
        public void ThenOnlyThatBanksShow()
        {
            CollectionAssert.AreEqual(new[] { 0, 2 }, m_Rows.itemsSource);
        }

        [Test]
        public void ThenRowsCannotBeMoved()
        {
            Assert.IsFalse(m_Rows.reorderable);
        }
    }
}
