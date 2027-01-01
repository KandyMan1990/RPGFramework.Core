using NUnit.Framework;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>A second party with nobody in it, asked for.</summary>
    internal sealed class WhenAnEmptyPartyIsPlayed
    {
        private IPartyStore m_Store;

        [SetUp]
        public void SetUp()
        {
            m_Store = Parties.MakeSeveral(2);
            m_Store.PlayParty(1);
        }

        [Test]
        public void ThenThePartyIsTheSame()
        {
            Assert.AreEqual(0, m_Store.ActiveParty);
            Assert.AreEqual(0, m_Store.GetRecordInSlot(0));
            Assert.AreEqual(1, m_Store.GetRecordInSlot(1));
        }
    }
}
