using NUnit.Framework;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>A game whose party is changed only where a script allows it, and filled as far as its members allow.</summary>
    internal sealed class WhenTheGameLeavesPartySelectToItsScripts
    {
        private IPartySelectStore m_Store;

        [SetUp]
        public void SetUp()
        {
            m_Store = PartySelects.Make(false, false);
        }

        [Test]
        public void ThenItIsNotOffered()
        {
            Assert.IsFalse(m_Store.IsPartySelectEnabled);
        }

        [Test]
        public void ThenThePartyMayNotBeShort()
        {
            Assert.IsFalse(m_Store.PartyMayBeShort);
        }
    }
}
