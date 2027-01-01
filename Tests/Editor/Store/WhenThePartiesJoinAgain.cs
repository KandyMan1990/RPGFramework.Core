using NUnit.Framework;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>Two parties joined again while the second is played, the player having been allowed to switch.</summary>
    internal sealed class WhenThePartiesJoinAgain
    {
        private IPartyStore m_Store;

        [SetUp]
        public void SetUp()
        {
            m_Store = Parties.Make(true, 2, out IMemoryService memory);
            memory.WriteBool(MemoryBank.Persistent, Parties.SwitchEnabledAt(2), true);
            m_Store.SetParty(1, new[] { Parties.THIRD });
            m_Store.PlayParty(1);

            Assert.IsTrue(m_Store.IsSwitchEnabled);

            m_Store.RejoinParties();
        }

        [Test]
        public void ThenThePartyBeingPlayedIsTheFirst()
        {
            Assert.AreEqual(0, m_Store.ActiveParty);
            Assert.AreEqual(2, m_Store.GetRecordInSlot(0));
            Assert.AreEqual(0, m_Store.GetPartyOf(2));
        }

        [Test]
        public void ThenTheOthersAreInNoParty()
        {
            Assert.AreEqual(-1, m_Store.GetPartyOf(0));
            Assert.AreEqual(-1, m_Store.GetPartyOf(1));
            Assert.IsTrue(m_Store.HasJoined(0));
        }

        [Test]
        public void ThenThePlayerMayNoLongerSwitch()
        {
            Assert.IsFalse(m_Store.IsSwitchEnabled);
        }
    }
}
