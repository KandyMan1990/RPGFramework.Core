using NUnit.Framework;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>Party select forbidden in a game that offers it anywhere, then reset, as a module entering a place does.</summary>
    internal sealed class WhenPartySelectIsReset
    {
        private IPartySelectStore m_Store;

        [SetUp]
        public void SetUp()
        {
            m_Store = PartySelects.Make(true, false);
            m_Store.SetPartySelectEnabled(false);
            m_Store.ResetPartySelectEnabled();
        }

        [Test]
        public void ThenItIsTheGamesPolicyAgain()
        {
            Assert.IsTrue(m_Store.IsPartySelectEnabled);
        }
    }
}
