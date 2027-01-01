using NUnit.Framework;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>The leader taken out of the party being played, and another party then played.</summary>
    internal sealed class WhenAPartyWithoutALeaderIsPutAway
    {
        [Test]
        public void ThenTheNextMemberLeadsIt()
        {
            IPartyStore store = Parties.MakeSeveral(2);

            store.SetParty(1, new[] { Parties.THIRD });
            store.RemoveFromParty(Parties.FIRST);
            store.PlayParty(1);

            Assert.AreEqual(1,  store.GetRecordInSlot(0, 0));
            Assert.AreEqual(-1, store.GetRecordInSlot(0, 1));
        }
    }
}
