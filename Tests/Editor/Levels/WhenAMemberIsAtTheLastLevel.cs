using NUnit.Framework;
using RPGFramework.Core.Levels;

namespace RPGFramework.Core.Tests.Levels
{
    /// <summary>A member at the last of three levels, given more experience, and then more than can be counted.</summary>
    internal sealed class WhenAMemberIsAtTheLastLevel
    {
        private LevelledRoster     m_Roster;
        private FakeGrowthProvider m_Provider;
        private IExperienceService m_Service;

        [SetUp]
        public void SetUp()
        {
            m_Roster   = new LevelledRoster();
            m_Provider = new FakeGrowthProvider(0, 0);
            m_Service  = new ExperienceService(m_Roster.Store, new FakeLevelProvider(100, 300), m_Provider);

            m_Roster.Put(0, 3, 300);
            m_Service.Give(0, 50);
        }

        [Test]
        public void ThenTheyStayAtIt()
        {
            Assert.That(m_Roster.Store.GetLevel(0), Is.EqualTo(3));
            Assert.That(m_Provider.Gained, Is.Empty);
        }

        [Test]
        public void ThenTheirExperienceIsStillCounted()
        {
            Assert.That(m_Roster.Store.GetExperience(0), Is.EqualTo(350));
        }

        [Test]
        public void ThenNothingIsLeftToTheNext()
        {
            Assert.That(m_Service.GetToNext(0), Is.Zero);
        }

        [Test]
        public void ThenExperienceStopsAtTheMostItCanHold()
        {
            m_Service.Give(0, uint.MaxValue);

            Assert.That(m_Roster.Store.GetExperience(0), Is.EqualTo(uint.MaxValue));
        }
    }
}
