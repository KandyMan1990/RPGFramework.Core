using NUnit.Framework;
using RPGFramework.Core.Levels;

namespace RPGFramework.Core.Tests.Levels
{
    /// <summary>A member at level 1 with 60 of the 100 the next level takes, given 50 more; the level says something.</summary>
    internal sealed class WhenExperienceReachesTheNextLevel
    {
        private const int   MEMBER = 1;
        private const ulong TEXT   = 0x7E57;

        private LevelledRoster     m_Roster;
        private FakeGrowthProvider m_Provider;
        private IExperienceService m_Service;
        private Growth             m_Growth;

        [SetUp]
        public void SetUp()
        {
            m_Roster   = new LevelledRoster();
            m_Provider = new FakeGrowthProvider(2, TEXT);
            m_Service  = new ExperienceService(m_Roster.Store, new FakeLevelProvider(100, 300), m_Provider);

            m_Roster.Put(MEMBER, 1, 60);

            m_Growth = m_Service.Give(MEMBER, 50);
        }

        [Test]
        public void ThenTheyAreAtIt()
        {
            Assert.That(m_Roster.Store.GetLevel(MEMBER), Is.EqualTo(2));
        }

        [Test]
        public void ThenTheirExperienceIsKept()
        {
            Assert.That(m_Roster.Store.GetExperience(MEMBER), Is.EqualTo(110));
        }

        [Test]
        public void ThenOneLevelIsReported()
        {
            Assert.That(m_Growth.Levels, Is.EqualTo(1));
        }

        [Test]
        public void ThenWhatTheLevelSaysIsReported()
        {
            Assert.That(m_Growth.Texts, Is.EqualTo(new[] { TEXT }));
        }

        [Test]
        public void ThenTheRestOfTheNextLevelIsLeft()
        {
            Assert.That(m_Service.GetToNext(MEMBER), Is.EqualTo(190));
        }

        [Test]
        public void ThenGivingNothingMoreRaisesNothing()
        {
            Growth nothing = m_Service.Give(MEMBER, 0);

            Assert.That(nothing.Levels, Is.Zero);
            Assert.That(nothing.Texts, Is.Empty);
            Assert.That(m_Provider.Gained, Is.EqualTo(new[] { 2 }));
        }

        [Test]
        public void ThenAnotherMemberIsUntouched()
        {
            Assert.That(m_Roster.Store.GetExperience(0), Is.Zero);
            Assert.That(m_Roster.Store.GetExperience(2), Is.Zero);
        }
    }
}
