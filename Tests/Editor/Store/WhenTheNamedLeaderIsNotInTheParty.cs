using NUnit.Framework;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>A party of the first and another of the second and third, the third named to lead.</summary>
    internal sealed class WhenTheNamedLeaderIsNotInTheParty
    {
        private IPartyStore m_Store;

        [SetUp]
        public void SetUp()
        {
            m_Store = Parties.MakeSeveral(2);
            m_Store.SetParty(new[] { Parties.FIRST });
            m_Store.SetParty(1, new[] { Parties.SECOND, Parties.THIRD });
            m_Store.SetLeader(Parties.THIRD);
        }

        [Test]
        public void ThenWhoeverIsFirstLeadsIt()
        {
            Assert.AreEqual(0, m_Store.GetRecordInLine(0, 0));
        }

        [Test]
        public void ThenTheyLeadThePartyTheyAreIn()
        {
            Assert.AreEqual(2, m_Store.GetRecordInLine(1, 0));
            Assert.AreEqual(1, m_Store.GetRecordInLine(1, 1));
        }

        [Test]
        public void ThenOneNoRecordNamesLeadsNobody()
        {
            m_Store.SetLeader(0x9999);

            Assert.AreEqual(1, m_Store.GetRecordInLine(1, 0));
        }
    }
}
