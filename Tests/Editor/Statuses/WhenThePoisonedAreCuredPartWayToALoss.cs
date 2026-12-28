using NUnit.Framework;

namespace RPGFramework.Core.Tests.Statuses
{
    /// <summary>
    /// A leader poisoned, at 2 HP every half second, cured a quarter of a second into their walk and poisoned again a step
    /// later.
    /// </summary>
    internal sealed class WhenThePoisonedAreCuredPartWayToALoss
    {
        private PartyWalk m_Party;

        [SetUp]
        public void SetUp()
        {
            m_Party = new PartyWalk(PartyWalk.Poison(2, 0), 100, 100, 100, 100).Give(PartyWalk.LEADER);

            m_Party.Walk(0.25f);
            m_Party.Cure(PartyWalk.LEADER);
            m_Party.Walk(0.0625f);
            m_Party.Give(PartyWalk.LEADER);
        }

        [Test]
        public void ThenTheyHaveAWholeIntervalFirst()
        {
            m_Party.Walk(0.4375f);

            Assert.That(m_Party.HitPoints(PartyWalk.LEADER), Is.EqualTo(100));
        }

        [Test]
        public void ThenTheyLoseHpAtItsEnd()
        {
            m_Party.Walk(0.5f);

            Assert.That(m_Party.HitPoints(PartyWalk.LEADER), Is.EqualTo(98));
        }
    }
}
