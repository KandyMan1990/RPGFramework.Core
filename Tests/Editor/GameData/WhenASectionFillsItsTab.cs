using NUnit.Framework;
using RPGFramework.Core.Editor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>A tab of one section that lays itself out over the whole tab, as the Fields tab's does.</summary>
    internal sealed class WhenASectionFillsItsTab
    {
        private VisualElement m_Page;

        [SetUp]
        public void SetUp()
        {
            GameDataTab tab = new GameDataTab(GameDataTabs.FIELDS, new IGameDataSection[] { new FakeFillingSection("Field Designer") });

            m_Page = GameDataPages.Make(tab);
        }

        [Test]
        public void ThenItsPageDoesNotScroll()
        {
            Assert.IsNull(m_Page as ScrollView);
        }

        [Test]
        public void ThenItGrowsToFillThePage()
        {
            Assert.AreEqual(1f, m_Page[0].style.flexGrow.value);
        }
    }
}
