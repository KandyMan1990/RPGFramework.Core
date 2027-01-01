using NUnit.Framework;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>The third record put in the second party's first slot, while the first is played and then once the second is.</summary>
    internal sealed class WhenARecordIsPutInASlotOfAnotherParty
    {
        private IPartyStore m_Store;

        [SetUp]
        public void SetUp()
        {
            m_Store = Parties.Make(true, 2, out IMemoryService _);
            m_Store.SetRecordInSlot(1, 0, 2);
        }

        [Test]
        public void ThenThatPartyHoldsIt()
        {
            Assert.AreEqual(2, m_Store.GetRecordInSlot(1, 0));
            Assert.AreEqual(1, m_Store.GetPartyOf(2));
        }

        [Test]
        public void ThenThePartyBeingPlayedKeepsItsOwn()
        {
            Assert.AreEqual(0, m_Store.GetRecordInSlot(0));
            Assert.AreEqual(1, m_Store.GetRecordInSlot(1));
        }

        [Test]
        public void ThenOncePlayedItIsWrittenThere()
        {
            m_Store.PlayParty(1);
            m_Store.SetRecordInSlot(1, 1, 3);

            Assert.AreEqual(3, m_Store.GetRecordInSlot(1));
        }
    }
}
