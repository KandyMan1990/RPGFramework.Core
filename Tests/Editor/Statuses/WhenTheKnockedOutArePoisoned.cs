using NUnit.Framework;

namespace RPGFramework.Core.Tests.Statuses
{
    /// <summary>A leader at 0 HP and a second at 1, both poisoned at 2 HP every half second, after a second walked.</summary>
    internal sealed class WhenTheKnockedOutArePoisoned
    {
        private PartyWalk m_Party;

        [SetUp]
        public void SetUp()
        {
            m_Party = new PartyWalk(PartyWalk.Poison(2, 0), 0, 1, 100, 100).Give(PartyWalk.LEADER).Give(PartyWalk.SECOND);

            m_Party.Walk(1f);
        }

        [Test]
        public void ThenTheyStayKnockedOut()
        {
            Assert.That(m_Party.HitPoints(PartyWalk.LEADER), Is.Zero);
        }

        [Test]
        public void ThenNoSoundIsPlayedAsNobodyLosesAny()
        {
            Assert.That(m_Party.SoundsPlayed, Is.Zero);
        }
    }
}
