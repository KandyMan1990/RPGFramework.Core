using NUnit.Framework;
using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>
    /// Two tabs, one whose section holds edits it has not saved, and one whose section could hold some but does not,
    /// beside a section that never can.
    /// </summary>
    internal sealed class WhenASectionHoldsUnsavedChanges
    {
        private FakeChangingSection m_Changed;
        private FakeChangingSection m_Unchanged;
        private GameDataChanges     m_Changes;

        [SetUp]
        public void SetUp()
        {
            m_Changed   = new FakeChangingSection("Field Designer", true);
            m_Unchanged = new FakeChangingSection("Scenario", false);

            GameDataTab[] tabs =
            {
                new GameDataTab(GameDataTabs.FIELDS, new IGameDataSection[] { m_Changed }),
                new GameDataTab(GameDataTabs.SYSTEM, new IGameDataSection[] { new FakeSection(GameDataTabs.SYSTEM, GameDataTabs.SYSTEM_ORDER, "System Sound Config"), m_Unchanged })
            };

            m_Changes = new GameDataChanges(tabs);
        }

        [Test]
        public void ThenTheWindowHasThem()
        {
            Assert.IsTrue(m_Changes.HasUnsavedChanges);
        }

        [Test]
        public void ThenSavingSavesOnlyTheSectionHoldingThem()
        {
            m_Changes.SaveChanges();

            Assert.AreEqual(1, m_Changed.Saves);
            Assert.AreEqual(0, m_Unchanged.Saves);
        }

        [Test]
        public void ThenOnceSavedTheWindowHasNone()
        {
            m_Changes.SaveChanges();

            Assert.IsFalse(m_Changes.HasUnsavedChanges);
        }

        [Test]
        public void ThenClosingLetsEverySectionGo()
        {
            m_Changes.DiscardChanges();

            Assert.AreEqual(1, m_Changed.Discards);
            Assert.AreEqual(1, m_Unchanged.Discards);
        }
    }
}
