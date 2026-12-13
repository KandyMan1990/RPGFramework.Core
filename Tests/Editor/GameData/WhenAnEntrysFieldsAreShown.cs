using System.Collections;
using NUnit.Framework;
using UnityEditor.UIElements;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>An entry chosen in a list on a tab, its fields beside the list.</summary>
    internal sealed class WhenAnEntrysFieldsAreShown
    {
        private PageWindow m_Window;

        [SetUp]
        public void SetUp()
        {
            m_Window = new PageWindow("Potion", "Tent");

            m_Window.List.Choose(0);
        }

        [TearDown]
        public void TearDown()
        {
            m_Window.Close();
        }

        [UnityTest]
        public IEnumerator ThenTheirLabelsAreWhole()
        {
            yield return m_Window.LayOut();

            Label name = Detail().Q<PropertyField>().Q<Label>();

            Assert.Greater(name.layout.width, name.MeasureTextSize(name.text, 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined).x);
        }

        [UnityTest]
        public IEnumerator ThenTheyNeedNoScrollingAcross()
        {
            yield return m_Window.LayOut();

            Assert.AreEqual(DisplayStyle.None, Detail().horizontalScroller.resolvedStyle.display);
        }

        // The fields' side, as the list of names scrolls in one of its own.
        private ScrollView Detail()
        {
            PropertyField field = m_Window.List.Q<PropertyField>();

            return field.GetFirstAncestorOfType<ScrollView>();
        }
    }
}
