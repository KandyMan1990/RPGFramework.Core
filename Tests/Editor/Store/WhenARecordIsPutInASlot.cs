using NUnit.Framework;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>The third record put in the party's empty last slot.</summary>
    internal sealed class WhenARecordIsPutInASlot
    {
        private IPartyStore m_Store;

        [SetUp]
        public void SetUp()
        {
            m_Store = Parties.Make(true);
            m_Store.SetRecordInSlot(0, 2, 2);
        }

        [Test]
        public void ThenTheSlotHoldsIt()
        {
            Assert.AreEqual(2, m_Store.GetRecordInSlot(2));
        }

        [Test]
        public void ThenTheOtherSlotsKeepTheirs()
        {
            Assert.AreEqual(0, m_Store.GetRecordInSlot(0));
            Assert.AreEqual(1, m_Store.GetRecordInSlot(1));
        }
    }
}
