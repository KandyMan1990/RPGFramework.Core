using NUnit.Framework;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>A character no record names locked, with the roster's last record free.</summary>
    internal sealed class WhenACharacterNoRecordNamesIsLocked
    {
        private IPartyStore m_Store;

        [SetUp]
        public void SetUp()
        {
            m_Store = Parties.Make(true);
            m_Store.SetLocked(Parties.NEW, true);
        }

        [Test]
        public void ThenNoRecordIsLocked()
        {
            for (int record = 0; record < m_Store.RosterSize; record++)
            {
                Assert.IsFalse(m_Store.IsLocked(record));
            }
        }

        [Test]
        public void ThenTheyTakeNoRecord()
        {
            Assert.AreEqual(-1, m_Store.FindRecord(Parties.NEW));
        }
    }
}
