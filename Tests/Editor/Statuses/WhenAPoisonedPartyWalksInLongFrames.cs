using NUnit.Framework;

namespace RPGFramework.Core.Tests.Statuses
{
    /// <summary>A poisoned leader at 100 HP, at 2 HP every half second, walking two and a quarter seconds in two frames.</summary>
    internal sealed class WhenAPoisonedPartyWalksInLongFrames
    {
        [Test]
        public void ThenTheyLoseAsMuchAsInShortOnes()
        {
            PartyWalk party = new PartyWalk(PartyWalk.Poison(2, 0), 100, 100, 100, 100).Give(PartyWalk.LEADER);

            party.WalkInOneFrame(1.25f);
            party.WalkInOneFrame(1f);

            Assert.That(party.HitPoints(PartyWalk.LEADER), Is.EqualTo(92));
        }
    }
}
