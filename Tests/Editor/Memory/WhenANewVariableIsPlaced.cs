using NUnit.Framework;
using RPGFramework.Core.Memory;
using UnityEngine;

namespace RPGFramework.Core.Tests.Memory
{
    /// <summary>A copy of "c" duplicated at the end of the list, sharing its id and offset, then placed by the map.</summary>
    internal sealed class WhenANewVariableIsPlaced
    {
        private VariableMapAsset m_Map;
        private uint             m_Next;

        [SetUp]
        public void SetUp()
        {
            m_Map  = MapWithAGap.Make();
            m_Next = ((IVariableMap)m_Map).LastVariableId + 1;

            MapAuthoring.Duplicate(m_Map, "c", "copy");

            m_Map.PlaceNew(new[] { MapAuthoring.PlaceOf(m_Map, "copy") });
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Map);
        }

        [Test]
        public void ThenItHasTheNextId()
        {
            Assert.AreEqual(m_Next, MapAuthoring.Named(m_Map, "copy").Id);
        }

        [Test]
        public void ThenItIsAtTheFirstFreeOffset()
        {
            Assert.AreEqual(12, MapWithAGap.OffsetOf(m_Map, "copy"));
        }

        [Test]
        public void ThenNoOtherVariableMoves()
        {
            int[] offsets =
            {
                MapWithAGap.OffsetOf(m_Map, "a"), MapWithAGap.OffsetOf(m_Map, "s"), MapWithAGap.OffsetOf(m_Map, "t"),
                MapWithAGap.OffsetOf(m_Map, "c"), MapWithAGap.OffsetOf(m_Map, "l"), MapWithAGap.OffsetOf(m_Map, "x")
            };

            CollectionAssert.AreEqual(new[] { 0, 4, 6, 8, 16, 0 }, offsets);
        }
    }
}
