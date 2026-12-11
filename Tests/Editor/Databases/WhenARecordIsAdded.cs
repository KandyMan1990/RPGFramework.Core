using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Tests.Memory;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>Add, for a record.</summary>
    internal sealed class WhenARecordIsAdded
    {
        private VariableMapAsset m_Map;

        [SetUp]
        public void SetUp()
        {
            m_Map = TestVariables.Map("a");

            TestVariables.List(m_Map, new FakeConfirmDialog(true)).Add(1);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Map);
        }

        [Test]
        public void ThenItHasOneField()
        {
            Assert.AreEqual(1, MapAuthoring.Named(m_Map, "NewRecord").Fields.Count);
        }
    }
}
