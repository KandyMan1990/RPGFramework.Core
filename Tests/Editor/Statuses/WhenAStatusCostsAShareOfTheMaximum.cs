using NUnit.Framework;

namespace RPGFramework.Core.Tests.Statuses
{
    /// <summary>A poisoned leader at 100 HP of 200, at 1 HP and 5% of the maximum every half second, walking half a second.</summary>
    internal sealed class WhenAStatusCostsAShareOfTheMaximum
    {
        [Test]
        public void ThenBothAreTaken()
        {
            PartyWalk party = new PartyWalk(PartyWalk.Poison(1, 5), 100, 100, 100, 100).Give(PartyWalk.LEADER);

            party.Walk(0.5f);

            Assert.That(party.HitPoints(PartyWalk.LEADER), Is.EqualTo(89));
        }
    }
}
