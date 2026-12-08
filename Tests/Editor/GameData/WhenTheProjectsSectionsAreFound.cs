using NUnit.Framework;
using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>Every section in the project, as the Game Data window finds them by type.</summary>
    internal sealed class WhenTheProjectsSectionsAreFound
    {
        private IGameDataSection[] m_Sections;

        [SetUp]
        public void SetUp()
        {
            m_Sections = GameDataSections.Find();
        }

        [Test]
        public void ThenCoresTabsAreAmongThem()
        {
            Assert.IsTrue(HasTab(GameDataTabs.VARIABLES));
            Assert.IsTrue(HasTab(GameDataTabs.SYSTEM));
        }

        [Test]
        public void ThenOneMadeWithArgumentsIsSkipped()
        {
            for (int i = 0; i < m_Sections.Length; i++)
            {
                Assert.IsNull(m_Sections[i] as FakeSection);
            }
        }

        private bool HasTab(string name)
        {
            for (int i = 0; i < m_Sections.Length; i++)
            {
                if (m_Sections[i].Tab == name)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
