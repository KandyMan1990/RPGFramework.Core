using NUnit.Framework;

namespace RPGFramework.Core.Tests.Input.Prompts
{
    /// <summary>A game with icons for a pad alone, and one key, its player on the keyboard.</summary>
    internal sealed class WhenAButtonHasNoIcon
    {
        private Prompting     m_Prompting;
        private ButtonSprites m_Icons;

        [SetUp]
        public void SetUp()
        {
            m_Prompting = new Prompting();
            m_Icons     = new ButtonSprites("Gamepad/buttonSouth", "Keyboard/w");
        }

        [TearDown]
        public void TearDown()
        {
            m_Prompting.Destroy();
            m_Icons.Destroy();
        }

        [Test]
        public void ThenItIsNamedInstead()
        {
            Assert.IsNull(m_Prompting.IconOf("Confirm", m_Icons));
            Assert.AreEqual("E", m_Prompting.NameOf("Confirm"));
        }

        [Test]
        public void ThenTheKeyThatHasOneIsDrawn()
        {
            Assert.AreEqual("Keyboard/w", m_Prompting.IconOf("Movement up", m_Icons));
        }

        [Test]
        public void ThenAllFourKeysAreStillNamed()
        {
            Assert.IsNull(m_Prompting.IconOf("Movement", m_Icons));
        }

        [Test]
        public void ThenAnActionThereIsNotHasNone()
        {
            Assert.IsNull(m_Prompting.IconOf("Confrim", m_Icons));
        }
    }
}
