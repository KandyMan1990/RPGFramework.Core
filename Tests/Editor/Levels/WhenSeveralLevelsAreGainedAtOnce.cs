using NUnit.Framework;
using RPGFramework.Core.Levels;

namespace RPGFramework.Core.Tests.Levels
{
    /// <summary>A member at level 1 given enough for level 4 at once, and another given the same a point at a time.</summary>
    internal sealed class WhenSeveralLevelsAreGainedAtOnce
    {
        private const int  AT_ONCE  = 0;
        private const int  BY_POINT = 1;
        private const uint AMOUNT   = 65;

        private LevelledRoster     m_Roster;
        private FakeGrowthProvider m_AtOnce;
        private FakeGrowthProvider m_ByPoint;
        private Growth             m_Growth;

        [SetUp]
        public void SetUp()
        {
            FakeLevelProvider levels = new FakeLevelProvider(10, 30, 60, 100);

            m_Roster  = new LevelledRoster();
            m_AtOnce  = new FakeGrowthProvider(0, 0);
            m_ByPoint = new FakeGrowthProvider(0, 0);

            m_Roster.Put(AT_ONCE, 1, 0);
            m_Roster.Put(BY_POINT, 1, 0);

            IExperienceService atOnce  = new ExperienceService(m_Roster.Store, levels, m_AtOnce);
            IExperienceService byPoint = new ExperienceService(m_Roster.Store, levels, m_ByPoint);

            m_Growth = atOnce.Give(AT_ONCE, AMOUNT);

            for (int i = 0; i < AMOUNT; i++)
            {
                byPoint.Give(BY_POINT, 1);
            }
        }

        [Test]
        public void ThenTheyAreAtTheLast()
        {
            Assert.That(m_Roster.Store.GetLevel(AT_ONCE), Is.EqualTo(4));
            Assert.That(m_Growth.Levels, Is.EqualTo(3));
        }

        [Test]
        public void ThenEachIsGainedInOrder()
        {
            Assert.That(m_AtOnce.Gained, Is.EqualTo(new[] { 2, 3, 4 }));
        }

        [Test]
        public void ThenALittleAtATimeComesToTheSame()
        {
            Assert.That(m_Roster.Store.GetLevel(BY_POINT), Is.EqualTo(4));
            Assert.That(m_Roster.Store.GetExperience(BY_POINT), Is.EqualTo(AMOUNT));
            Assert.That(m_ByPoint.Gained, Is.EqualTo(new[] { 2, 3, 4 }));
        }
    }
}
