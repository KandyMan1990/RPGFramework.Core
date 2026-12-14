using NUnit.Framework;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>Party select allowed in a game that leaves it to its scripts.</summary>
    internal sealed class WhenPartySelectIsAllowed
    {
        private IPartySelectStore m_Store;

        [SetUp]
        public void SetUp()
        {
            m_Store = PartySelects.Make(false, false);
            m_Store.SetPartySelectEnabled(true);
        }

        [Test]
        public void ThenItIsOffered()
        {
            Assert.IsTrue(m_Store.IsPartySelectEnabled);
        }
    }
}
