using NUnit.Framework;
using RPGFramework.Core.Memory;
using UnityEngine;

namespace RPGFramework.Core.Tests.Memory
{
    /// <summary>
    /// A copy of "c" before it in the list, sharing its id and offset, then placed by the map: the repair alone would
    /// keep the id and place for the copy, as the earlier of the two, and give the original new ones.
    /// </summary>
    internal sealed class WhenACopyIsPastedBeforeItsOriginal
    {
        private VariableMapAsset m_Map;
        private uint             m_Id;

        [SetUp]
        public void SetUp()
        {
            m_Map = MapWithAGap.Make();
            m_Id  = MapAuthoring.Named(m_Map, "c").Id;

            int copy = MapAuthoring.DuplicateBefore(m_Map, "c", "copy");

            m_Map.PlaceNew(new[] { copy });
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Map);
        }

        [Test]
        public void ThenTheOriginalKeepsItsId()
        {
            Assert.AreEqual(m_Id, MapAuthoring.Named(m_Map, "c").Id);
        }

        [Test]
        public void ThenTheOriginalKeepsItsOffset()
        {
            Assert.AreEqual(8, MapWithAGap.OffsetOf(m_Map, "c"));
        }
    }
}
