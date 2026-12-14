using NUnit.Framework;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>A game whose party may be left with a slot empty.</summary>
    internal sealed class WhenAShortPartyIsAllowed
    {
        private IPartySelectStore m_Store;

        [SetUp]
        public void SetUp()
        {
            m_Store = PartySelects.Make(false, true);
        }

        [Test]
        public void ThenTheStoreSaysSo()
        {
            Assert.IsTrue(m_Store.PartyMayBeShort);
        }
    }
}
