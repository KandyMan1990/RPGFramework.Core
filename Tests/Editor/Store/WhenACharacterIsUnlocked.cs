using NUnit.Framework;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>The character in the party's first slot locked, then unlocked.</summary>
    internal sealed class WhenACharacterIsUnlocked
    {
        private IPartyStore m_Store;

        [SetUp]
        public void SetUp()
        {
            m_Store = Parties.Make(true);
            m_Store.SetLocked(Parties.FIRST, true);
            m_Store.SetLocked(Parties.FIRST, false);
        }

        [Test]
        public void ThenTheirRecordIsNotLocked()
        {
            Assert.IsFalse(m_Store.IsLocked(0));
        }
    }
}
