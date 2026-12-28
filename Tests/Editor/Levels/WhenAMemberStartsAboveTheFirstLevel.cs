using NUnit.Framework;
using RPGFramework.Core.Levels;

namespace RPGFramework.Core.Tests.Levels
{
    /// <summary>A member a new game starts at level 3 with no experience, and one whose level has become cheaper than they have.</summary>
    internal sealed class WhenAMemberStartsAboveTheFirstLevel
    {
        private const int STARTED = 0;
        private const int PAST    = 1;

        private LevelledRoster     m_Roster;
        private IExperienceService m_Service;

        [SetUp]
        public void SetUp()
        {
            m_Roster  = new LevelledRoster();
            m_Service = new ExperienceService(m_Roster.Store, new FakeLevelProvider(100, 300, 600), new FakeGrowthProvider(0, 0));

            m_Roster.Put(STARTED, 3, 0);
            m_Roster.Put(PAST, 2, 450);
        }

        [Test]
        public void ThenTheyNeedOnlyWhatTheNextLevelTakes()
        {
            Assert.That(m_Service.GetToNext(STARTED), Is.EqualTo(300));
        }

        [Test]
        public void ThenTheyCountAsHavingJustReachedIt()
        {
            m_Service.Give(STARTED, 10);

            Assert.That(m_Roster.Store.GetExperience(STARTED), Is.EqualTo(310));
            Assert.That(m_Roster.Store.GetLevel(STARTED), Is.EqualTo(3));
        }

        [Test]
        public void ThenOneAlreadyPastTheNextLevelNeedsAPoint()
        {
            Assert.That(m_Service.GetToNext(PAST), Is.EqualTo(1));

            m_Service.Give(PAST, 1);

            Assert.That(m_Roster.Store.GetLevel(PAST), Is.EqualTo(3));
        }
    }
}
