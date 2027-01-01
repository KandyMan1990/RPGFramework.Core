using NUnit.Framework;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>The party of all three slots, its members one after another named to lead.</summary>
    internal sealed class WhenALeaderIsNamed
    {
        private IPartyStore m_Store;

        [SetUp]
        public void SetUp()
        {
            m_Store = Parties.Make(true);
            m_Store.SetParty(new[] { Parties.FIRST, Parties.SECOND, Parties.THIRD });
        }

        [TestCase(Parties.FIRST,  0, 1, 2)]
        [TestCase(Parties.SECOND, 1, 0, 2)]
        [TestCase(Parties.THIRD,  2, 0, 1)]
        public void ThenTheyAreFirstInLineAndTheOthersKeepTheirOrder(ulong leader, int first, int second, int third)
        {
            m_Store.SetLeader(leader);

            Assert.AreEqual(first,  m_Store.GetRecordInLine(0, 0));
            Assert.AreEqual(second, m_Store.GetRecordInLine(0, 1));
            Assert.AreEqual(third,  m_Store.GetRecordInLine(0, 2));
        }

        [Test]
        public void ThenThePartysOrderIsAsItWas()
        {
            m_Store.SetLeader(Parties.THIRD);

            Assert.AreEqual(0, m_Store.GetRecordInSlot(0));
            Assert.AreEqual(1, m_Store.GetRecordInSlot(1));
            Assert.AreEqual(2, m_Store.GetRecordInSlot(2));
        }

        [Test]
        public void ThenTheyLeadWhateverPlaceTheyAreMovedTo()
        {
            m_Store.SetLeader(Parties.FIRST);
            m_Store.SetParty(new[] { Parties.SECOND, Parties.THIRD, Parties.FIRST });

            Assert.AreEqual(0, m_Store.GetRecordInLine(0, 0));
            Assert.AreEqual(1, m_Store.GetRecordInLine(0, 1));
        }

        [Test]
        public void ThenAnEmptySlotKeepsItsPlaceInLine()
        {
            m_Store.SetLeader(Parties.THIRD);
            m_Store.RemoveFromParty(Parties.SECOND);

            Assert.AreEqual(2,  m_Store.GetRecordInLine(0, 0));
            Assert.AreEqual(0,  m_Store.GetRecordInLine(0, 1));
            Assert.AreEqual(-1, m_Store.GetRecordInLine(0, 2));
        }
    }
}
