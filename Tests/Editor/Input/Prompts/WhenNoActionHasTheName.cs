using NUnit.Framework;

namespace RPGFramework.Core.Tests.Input.Prompts
{
    /// <summary>A button named by something that is no action of the game's.</summary>
    internal sealed class WhenNoActionHasTheName
    {
        private Prompting m_Prompting;

        [SetUp]
        public void SetUp()
        {
            m_Prompting = new Prompting();
        }

        [TearDown]
        public void TearDown()
        {
            m_Prompting.Destroy();
        }

        [Test]
        public void ThenThereIsNoButton()
        {
            Assert.IsNull(m_Prompting.NameOf("Jump"));
        }

        [Test]
        public void ThenThereIsNoneForNothing()
        {
            Assert.IsNull(m_Prompting.NameOf(string.Empty));
        }

        [Test]
        public void ThenThereIsNoneForADirectionTheActionLacks()
        {
            Assert.IsNull(m_Prompting.NameOf("Movement sideways"));
        }

        [Test]
        public void ThenThereIsNoneForAMapAlone()
        {
            Assert.IsNull(m_Prompting.NameOf("Battle/"));
        }
    }
}
