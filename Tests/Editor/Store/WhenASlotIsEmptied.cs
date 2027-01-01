using NUnit.Framework;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>The leader's slot emptied, as party select writes a party it leaves.</summary>
    internal sealed class WhenASlotIsEmptied
    {
        private IPartyStore m_Store;

        [SetUp]
        public void SetUp()
        {
            m_Store = Parties.Make(true);
            m_Store.SetRecordInSlot(0, 0, -1);
        }

        [Test]
        public void ThenItIsEmpty()
        {
            Assert.AreEqual(-1, m_Store.GetRecordInSlot(0));
        }

        [Test]
        public void ThenTheCharacterIsInNoSlot()
        {
            Assert.AreEqual(-1, m_Store.FindSlot(Parties.FIRST));
        }

        [Test]
        public void ThenTheyHaveStillJoined()
        {
            Assert.IsTrue(m_Store.HasJoined(0));
        }
    }
}
