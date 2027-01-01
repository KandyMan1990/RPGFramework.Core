using NUnit.Framework;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>A second party of one, played in place of the first.</summary>
    internal sealed class WhenAnotherPartyIsPlayed
    {
        private IPartyStore m_Store;

        [SetUp]
        public void SetUp()
        {
            m_Store = Parties.MakeSeveral(2);
            m_Store.SetParty(1, new[] { Parties.THIRD });
            m_Store.PlayParty(1);
        }

        [Test]
        public void ThenItIsTheParty()
        {
            Assert.AreEqual(1,  m_Store.ActiveParty);
            Assert.AreEqual(2,  m_Store.GetRecordInSlot(0));
            Assert.AreEqual(-1, m_Store.GetRecordInSlot(1));
            Assert.AreEqual(1,  m_Store.GetPartyOf(2));
        }

        [Test]
        public void ThenTheFirstWaitsInItsOrder()
        {
            Assert.AreEqual(0, m_Store.GetRecordInSlot(0, 0));
            Assert.AreEqual(1, m_Store.GetRecordInSlot(0, 1));
        }

        [Test]
        public void ThenTheFirstComesBackInItsOrder()
        {
            m_Store.PlayParty(0);

            Assert.AreEqual(0, m_Store.ActiveParty);
            Assert.AreEqual(0, m_Store.GetRecordInSlot(0));
            Assert.AreEqual(1, m_Store.GetRecordInSlot(1));
            Assert.AreEqual(2, m_Store.GetRecordInSlot(1, 0));
        }

        [Test]
        public void ThenTheFirstIsStillSetByItsNumber()
        {
            m_Store.SetParty(0, new[] { Parties.SECOND, Parties.FIRST });
            m_Store.PlayParty(0);

            Assert.AreEqual(1, m_Store.GetRecordInSlot(0));
            Assert.AreEqual(0, m_Store.GetRecordInSlot(1));
        }
    }
}
