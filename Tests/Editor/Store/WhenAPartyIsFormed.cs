using NUnit.Framework;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>The second of three parties set to two characters, one from the party being played and one not joined.</summary>
    internal sealed class WhenAPartyIsFormed
    {
        private IPartyStore m_Store;

        [SetUp]
        public void SetUp()
        {
            m_Store = Parties.MakeSeveral(3);
            m_Store.SetParty(1, new[] { Parties.THIRD, Parties.SECOND });
        }

        [Test]
        public void ThenItHoldsThemInOrder()
        {
            Assert.AreEqual(2,  m_Store.GetRecordInSlot(1, 0));
            Assert.AreEqual(1,  m_Store.GetRecordInSlot(1, 1));
            Assert.AreEqual(-1, m_Store.GetRecordInSlot(1, 2));
        }

        [Test]
        public void ThenEachHasJoinedAndIsInItAlone()
        {
            Assert.IsTrue(m_Store.HasJoined(2));
            Assert.AreEqual(1, m_Store.GetPartyOf(1));
            Assert.AreEqual(1, m_Store.GetPartyOf(2));
        }

        [Test]
        public void ThenThePartyBeingPlayedKeepsTheRest()
        {
            Assert.AreEqual(0,  m_Store.ActiveParty);
            Assert.AreEqual(0,  m_Store.GetRecordInSlot(0));
            Assert.AreEqual(-1, m_Store.GetRecordInSlot(1));
        }

        [Test]
        public void ThenOneMovedToAThirdPartyLeavesTheNextToLead()
        {
            m_Store.SetParty(2, new[] { Parties.THIRD });

            Assert.AreEqual(1,  m_Store.GetRecordInSlot(1, 0));
            Assert.AreEqual(-1, m_Store.GetRecordInSlot(1, 1));
            Assert.AreEqual(2,  m_Store.GetPartyOf(2));
        }

        [Test]
        public void ThenItsLeaderLeavingTheStoryLeavesTheNextToLead()
        {
            m_Store.SetJoined(Parties.THIRD, false);

            Assert.AreEqual(1,  m_Store.GetRecordInSlot(1, 0));
            Assert.AreEqual(-1, m_Store.GetPartyOf(2));
        }

        [Test]
        public void ThenOneAddedToThePartyLeavesIt()
        {
            m_Store.AddToParty(Parties.SECOND);

            Assert.AreEqual(0,  m_Store.GetPartyOf(1));
            Assert.AreEqual(-1, m_Store.GetRecordInSlot(1, 1));
        }
    }
}
