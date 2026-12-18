using NUnit.Framework;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Memory;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.Databases
{
    internal sealed class WhenNoRosterRecordNamesACharacter
    {
        private const string RANGER = "Ranger";

        private VariableMapAsset m_Map;
        private VisualElement    m_Values;

        [SetUp]
        public void SetUp()
        {
            m_Map    = TestRoster.Map();
            m_Values = CharacterStartingValues.Create(m_Map, RANGER);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Map);
        }

        [Test]
        public void ThenItSaysSo()
        {
            StringAssert.Contains(RANGER, m_Values.Q<HelpBox>().text);
        }

        [Test]
        public void ThenNoValuesShow()
        {
            Assert.IsNull(TestRoster.Field(m_Values, TestRoster.LEVEL));
        }
    }
}
