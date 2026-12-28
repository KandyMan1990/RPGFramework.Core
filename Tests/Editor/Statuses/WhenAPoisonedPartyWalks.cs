using NUnit.Framework;

namespace RPGFramework.Core.Tests.Statuses
{
    /// <summary>
    /// A leader at 100 HP, a second at 3 and one in the reserve poisoned, at 2 HP every half second, the third member well,
    /// after two and a quarter seconds walked.
    /// </summary>
    internal sealed class WhenAPoisonedPartyWalks
    {
        private PartyWalk m_Party;

        [SetUp]
        public void SetUp()
        {
            m_Party = new PartyWalk(PartyWalk.Poison(2, 0), 100, 3, 100, 100);

            m_Party.Give(PartyWalk.LEADER).Give(PartyWalk.SECOND).Give(PartyWalk.RESERVE);

            m_Party.Walk(2.25f);
        }

        [Test]
        public void ThenThePoisonedLoseHpAtEveryInterval()
        {
            Assert.That(m_Party.HitPoints(PartyWalk.LEADER), Is.EqualTo(92));
        }

        [Test]
        public void ThenItStopsAtOneHp()
        {
            Assert.That(m_Party.HitPoints(PartyWalk.SECOND), Is.EqualTo(1));
        }

        [Test]
        public void ThenTheWellLoseNothing()
        {
            Assert.That(m_Party.HitPoints(PartyWalk.THIRD), Is.EqualTo(100));
        }

        [Test]
        public void ThenTheReserveLosesNothing()
        {
            Assert.That(m_Party.HitPoints(PartyWalk.RESERVE), Is.EqualTo(100));
        }

        [Test]
        public void ThenEachLossPlaysItsSoundOnce()
        {
            Assert.That(m_Party.SoundsPlayed, Is.EqualTo(4));
        }
    }
}
