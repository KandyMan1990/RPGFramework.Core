using NUnit.Framework;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>The character in the party's second slot locked.</summary>
    internal sealed class WhenACharacterIsLocked
    {
        private IPartyStore m_Store;

        [SetUp]
        public void SetUp()
        {
            m_Store = Parties.Make(true);
            m_Store.SetLocked(Parties.SECOND, true);
        }

        [Test]
        public void ThenTheirRecordIsLocked()
        {
            Assert.IsTrue(m_Store.IsLocked(1));
        }

        [Test]
        public void ThenNoOtherRecordIs()
        {
            Assert.IsFalse(m_Store.IsLocked(0));
            Assert.IsFalse(m_Store.IsLocked(2));
        }

        [Test]
        public void ThenTheyStayInTheirSlot()
        {
            Assert.AreEqual(1, m_Store.FindSlot(Parties.SECOND));
        }
    }
}
