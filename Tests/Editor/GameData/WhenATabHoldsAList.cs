using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>A tab with a database's list and a small section below it, in a window with room for the list at its least and more.</summary>
    internal sealed class WhenATabHoldsAList
    {
        private PageWindow m_Window;

        [SetUp]
        public void SetUp()
        {
            m_Window = new PageWindow("Potion", "Tent");
        }

        [TearDown]
        public void TearDown()
        {
            m_Window.Close();
        }

        [UnityTest]
        public IEnumerator ThenItsPageNeedsNoScrolling()
        {
            yield return m_Window.LayOut();

            Assert.LessOrEqual(m_Window.Page.contentContainer.layout.height, m_Window.Page.contentViewport.layout.height);
        }

        [UnityTest]
        public IEnumerator ThenItsListTakesTheHeightLeft()
        {
            yield return m_Window.LayOut();

            Foldout last = m_Window.Page.Query<Foldout>().Last();

            Assert.AreEqual(m_Window.Page.contentViewport.layout.height, last.layout.yMax, 1f);
        }

        [UnityTest]
        public IEnumerator ThenAFoldedSectionGivesItsHeightBack()
        {
            yield return m_Window.LayOut();

            m_Window.Section.value = false;

            yield return m_Window.LayOut();

            Assert.Less(m_Window.Section.layout.height, 40f);
        }
    }
}
