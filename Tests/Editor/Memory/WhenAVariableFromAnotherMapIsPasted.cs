using NUnit.Framework;
using RPGFramework.Core.Memory;
using UnityEngine;

namespace RPGFramework.Core.Tests.Memory
{
    /// <summary>
    /// An int pasted from another map, holding the id of "b", which this map deleted, and an offset past the end of its
    /// bank, then placed by the map.
    /// </summary>
    internal sealed class WhenAVariableFromAnotherMapIsPasted
    {
        private VariableMapAsset m_Map;
        private uint             m_Next;

        [SetUp]
        public void SetUp()
        {
            m_Map  = MapWithAGap.Make();
            m_Next = ((IVariableMap)m_Map).LastVariableId + 1;

            // "b" was allocated just before "c".
            uint deleted = MapAuthoring.Named(m_Map, "c").Id - 1;

            MapAuthoring.Duplicate(m_Map, "c", "pasted");
            MapAuthoring.SetId(m_Map, "pasted", deleted);
            MapAuthoring.SetOffset(m_Map, "pasted", 900);

            m_Map.PlaceNew(new[] { MapAuthoring.PlaceOf(m_Map, "pasted") });
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Map);
        }

        [Test]
        public void ThenADeletedVariablesIdIsNotTaken()
        {
            Assert.AreEqual(m_Next, MapAuthoring.Named(m_Map, "pasted").Id);
        }

        [Test]
        public void ThenItIsNotPlacedPastTheEnd()
        {
            Assert.AreEqual(12, MapWithAGap.OffsetOf(m_Map, "pasted"));
        }
    }
}
