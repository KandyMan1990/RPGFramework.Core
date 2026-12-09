using NUnit.Framework;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Tests.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.Databases
{
    internal sealed class WhenACharacterIsChosen
    {
        private const int LEVEL_SET = 9;

        private VariableMapAsset m_Map;
        private VisualElement    m_Values;
        private EditorWindow     m_Window;

        // In a window's panel, as a value's change is sent only there.
        [SetUp]
        public void SetUp()
        {
            m_Map    = TestRoster.Map();
            m_Values = CharacterStartingValues.Create(m_Map, TestRoster.SQUALL);
            m_Window = EditorWindow.GetWindow<ScopePanel.PanelWindow>();

            m_Window.rootVisualElement.Add(m_Values);
        }

        [TearDown]
        public void TearDown()
        {
            m_Window.Close();
            Object.DestroyImmediate(m_Map);
        }

        [Test]
        public void ThenItsRosterRecordsValuesShow()
        {
            Assert.AreEqual(TestRoster.SQUALLS_LEVEL, TestRoster.Field(m_Values, TestRoster.LEVEL).value);
        }

        [Test]
        public void ThenAValueChangedThereIsTheMapsDefault()
        {
            TestRoster.Field(m_Values, TestRoster.LEVEL).value = LEVEL_SET;

            Assert.AreEqual(LEVEL_SET, TestRoster.DefaultOf(m_Map, TestRoster.SQUALLS, TestRoster.LEVEL));
        }
    }
}
