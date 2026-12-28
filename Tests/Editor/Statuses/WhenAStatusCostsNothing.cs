using NUnit.Framework;
using RPGFramework.Core.Databases;

namespace RPGFramework.Core.Tests.Statuses
{
    /// <summary>A blinded leader, the status costing nothing to walk with, after ten seconds walked.</summary>
    internal sealed class WhenAStatusCostsNothing
    {
        private PartyWalk m_Party;

        [SetUp]
        public void SetUp()
        {
            StatusDefinition blind = FakeStatusDatabase.Status(FakeStatusDatabase.BLIND, false, false);

            m_Party = new PartyWalk(blind, 100, 100, 100, 100).Give(PartyWalk.LEADER);

            m_Party.Walk(10f);
        }

        [Test]
        public void ThenNoHpIsLost()
        {
            Assert.That(m_Party.HitPoints(PartyWalk.LEADER), Is.EqualTo(100));
        }

        [Test]
        public void ThenNoSoundIsPlayed()
        {
            Assert.That(m_Party.SoundsPlayed, Is.Zero);
        }
    }
}
