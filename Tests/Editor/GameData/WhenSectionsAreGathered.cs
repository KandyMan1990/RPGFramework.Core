using NUnit.Framework;
using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>
    /// Sections from several packages, and a game's own tab, named in lower case, whose first section's order comes
    /// before every other, arranged into the Game Data window's tabs.
    /// </summary>
    internal sealed class WhenSectionsAreGathered
    {
        private const string CARDS = "cards";

        private GameDataTab[] m_Tabs;

        [SetUp]
        public void SetUp()
        {
            IGameDataSection[] sections =
            {
                new FakeSection(GameDataTabs.SYSTEM, GameDataTabs.SYSTEM_ORDER + 50, "Menu UI Provider"),
                new FakeSection(GameDataTabs.ITEMS, GameDataTabs.ITEMS_ORDER, "Item Database"),
                new FakeSection(CARDS, 1500, "Card Rules"),
                new FakeSection(GameDataTabs.SYSTEM, GameDataTabs.SYSTEM_ORDER, "System Sound Config"),
                new FakeSection(GameDataTabs.VARIABLES, GameDataTabs.VARIABLES_ORDER, "Variable Map"),
                new FakeSection(CARDS, 100, "Card Database"),
                new FakeSection(GameDataTabs.SYSTEM, GameDataTabs.SYSTEM_ORDER + 10, "Transition Config")
            };

            m_Tabs = GameDataSections.Arrange(sections);
        }

        [Test]
        public void ThenTabsAreInAlphabeticalOrder()
        {
            string[] names = new string[m_Tabs.Length];

            for (int i = 0; i < m_Tabs.Length; i++)
            {
                names[i] = m_Tabs[i].Name;
            }

            CollectionAssert.AreEqual(new[] { CARDS, GameDataTabs.ITEMS, GameDataTabs.SYSTEM, GameDataTabs.VARIABLES }, names);
        }

        [Test]
        public void ThenSectionsOfOneTabAreInOrder()
        {
            CollectionAssert.AreEqual(new[] { "Card Database", "Card Rules" }, TitlesOf(m_Tabs[0]));
        }

        [Test]
        public void ThenSectionsFromSeveralPackagesShareATab()
        {
            CollectionAssert.AreEqual(new[] { "System Sound Config", "Transition Config", "Menu UI Provider" }, TitlesOf(m_Tabs[2]));
        }

        private static string[] TitlesOf(GameDataTab tab)
        {
            IGameDataSection[] sections = tab.Sections;
            string[]           titles   = new string[sections.Length];

            for (int i = 0; i < sections.Length; i++)
            {
                titles[i] = sections[i].Title;
            }

            return titles;
        }
    }
}
