using NUnit.Framework;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Tests.Memory;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>Add, for a value, with Session shown and "NewVariable" taken.</summary>
    internal sealed class WhenAVariableIsAdded
    {
        private VariableMapAsset m_Map;

        [SetUp]
        public void SetUp()
        {
            m_Map = TestVariables.Map("NewVariable");

            EntryListView list = TestVariables.List(m_Map, new FakeConfirmDialog(true));

            list.Filter(TestVariables.Choice(MemoryBank.Session));
            list.Add(0);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Map);
        }

        [Test]
        public void ThenItHasAFreeName()
        {
            Assert.IsNotNull(MapAuthoring.Named(m_Map, "NewVariable2"));
        }

        [Test]
        public void ThenItIsInTheBankShown()
        {
            Assert.AreEqual(MemoryBank.Session, MapAuthoring.Named(m_Map, "NewVariable2").Bank);
        }
    }
}
