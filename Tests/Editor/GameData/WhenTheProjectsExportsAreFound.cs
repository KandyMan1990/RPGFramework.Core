using NUnit.Framework;
using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>Every export in the project, as the Game Data window finds them by type.</summary>
    internal sealed class WhenTheProjectsExportsAreFound
    {
        private IGameDataExport[] m_Exports;

        [SetUp]
        public void SetUp()
        {
            m_Exports = GameDataExports.Find();
        }

        [Test]
        public void ThenCoresAreAmongThem()
        {
            Assert.IsTrue(HasTab(GameDataTabs.TEXT));
            Assert.IsTrue(HasTab(GameDataTabs.ITEMS));
            Assert.IsTrue(HasTab(GameDataTabs.SOUND_EFFECTS));
        }

        [Test]
        public void ThenTheyAreInOrder()
        {
            for (int i = 1; i < m_Exports.Length; i++)
            {
                Assert.LessOrEqual(m_Exports[i - 1].Order, m_Exports[i].Order);
            }
        }

        [Test]
        public void ThenOneMadeWithArgumentsIsSkipped()
        {
            for (int i = 0; i < m_Exports.Length; i++)
            {
                Assert.IsNull(m_Exports[i] as FakeExport);
            }
        }

        private bool HasTab(string name)
        {
            for (int i = 0; i < m_Exports.Length; i++)
            {
                if (m_Exports[i].Tab == name)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
