using NUnit.Framework;
using RPGFramework.Core.Memory;
using UnityEngine;

namespace RPGFramework.Core.Tests.Memory
{
    /// <summary>"a" grown over "s" and "t" and validated before the inspector moves them.</summary>
    internal sealed class WhenTwoVariablesOverlap
    {
        private VariableMapAsset m_Map;
        private string[]         m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Map = MapWithAGap.Make();

            MapAuthoring.SetCount(m_Map, "a", 2);

            m_Problems = m_Map.Validate();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Map);
        }

        [Test]
        public void ThenEachPairIsNamed()
        {
            CollectionAssert.IsSubsetOf(new[] { "'a' (Persistent 0..8) overlaps 's' (4..6)", "'a' (Persistent 0..8) overlaps 't' (6..7)" }, m_Problems);
        }
    }
}
