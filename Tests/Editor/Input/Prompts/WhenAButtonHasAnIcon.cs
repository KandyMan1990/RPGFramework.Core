using NUnit.Framework;
using UnityEngine.InputSystem;

namespace RPGFramework.Core.Tests.Input.Prompts
{
    /// <summary>A game with icons for any pad's south button and left stick, its player on a pad.</summary>
    internal sealed class WhenAButtonHasAnIcon
    {
        private Prompting     m_Prompting;
        private ButtonSprites m_Icons;

        [SetUp]
        public void SetUp()
        {
            m_Prompting = new Prompting();
            m_Icons     = new ButtonSprites("Gamepad/buttonSouth", "Gamepad/leftStick");

            m_Prompting.Press(InputSystem.AddDevice<Gamepad>().buttonSouth);
        }

        [TearDown]
        public void TearDown()
        {
            m_Prompting.Destroy();
            m_Icons.Destroy();
        }

        [Test]
        public void ThenItIsTheOneNamedForIt()
        {
            Assert.AreEqual("Gamepad/buttonSouth", m_Prompting.IconOf("Confirm", m_Icons));
        }

        [Test]
        public void ThenADirectionOnTheWholeStickIsTheSticks()
        {
            Assert.AreEqual("Gamepad/leftStick", m_Prompting.IconOf("Movement up", m_Icons));
        }

        [Test]
        public void ThenAnActionWithNoButtonOnThePadHasNone()
        {
            Assert.IsNull(m_Prompting.IconOf("Menu", m_Icons));
        }

        [Test]
        public void ThenATextDrawnWithNoIconsNamesIt()
        {
            m_Icons.Destroy();

            Assert.IsNull(m_Prompting.IconOf("Confirm", m_Icons));
        }

        [Test]
        public void ThenItIsNamedAsItsSpriteIsWrittenWhateverItsCase()
        {
            ButtonSprites icons = new ButtonSprites("gamepad/ButtonSouth");

            try
            {
                Assert.AreEqual("gamepad/ButtonSouth", m_Prompting.IconOf("Confirm", icons));
            }
            finally
            {
                icons.Destroy();
            }
        }
    }
}
