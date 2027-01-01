using NUnit.Framework;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>The party of the first two, nobody named to lead, and its last slot empty.</summary>
    internal sealed class WhenNobodyIsNamed
    {
        private IPartyStore m_Store;

        [SetUp]
        public void SetUp()
        {
            m_Store = Parties.Make(true);
        }

        [Test]
        public void ThenTheLineIsThePartysOrder()
        {
            Assert.AreEqual(0,  m_Store.GetRecordInLine(0, 0));
            Assert.AreEqual(1,  m_Store.GetRecordInLine(0, 1));
            Assert.AreEqual(-1, m_Store.GetRecordInLine(0, 2));
        }

        [Test]
        public void ThenNobodyLeadsAPartyWithItsFirstSlotEmpty()
        {
            m_Store.RemoveFromParty(Parties.FIRST);

            Assert.AreEqual(-1, m_Store.GetRecordInLine(0, 0));
        }

        [Test]
        public void ThenWhoeverIsFirstLeadsAgainOnceOneWasNamed()
        {
            m_Store.SetLeader(Parties.SECOND);
            m_Store.SetLeader(0);

            Assert.AreEqual(0, m_Store.GetRecordInLine(0, 0));
        }
    }
}
