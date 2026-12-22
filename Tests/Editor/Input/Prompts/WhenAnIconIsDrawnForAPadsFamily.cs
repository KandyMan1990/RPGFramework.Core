using NUnit.Framework;
using UnityEngine.InputSystem;

namespace RPGFramework.Core.Tests.Input.Prompts
{
    /// <summary>
    /// A game with icons for any pad and its own for one family's south button, and a pad of a layout based on that
    /// family's, as a platform's are.
    /// </summary>
    internal sealed class WhenAnIconIsDrawnForAPadsFamily
    {
        private Prompting     m_Prompting;
        private ButtonSprites m_Icons;

        [SetUp]
        public void SetUp()
        {
            m_Prompting = new Prompting();
            m_Icons     = new ButtonSprites("Gamepad/buttonSouth", "Gamepad/leftStick", "DualShockGamepad/buttonSouth");

            InputSystem.RegisterLayout("{ \"name\" : \"PadOfThatFamily\", \"extend\" : \"DualShockGamepad\" }");
        }

        [TearDown]
        public void TearDown()
        {
            m_Prompting.Destroy();
            m_Icons.Destroy();
        }

        [Test]
        public void ThenAPadOfItShowsItsOwn()
        {
            PickUp("PadOfThatFamily");

            Assert.AreEqual("DualShockGamepad/buttonSouth", m_Prompting.IconOf("Confirm", m_Icons));
        }

        [Test]
        public void ThenAButtonTheFamilyHasNoIconForShowsAnyPads()
        {
            PickUp("PadOfThatFamily");

            Assert.AreEqual("Gamepad/leftStick", m_Prompting.IconOf("Movement", m_Icons));
        }

        [Test]
        public void ThenAnotherPadShowsAnyPads()
        {
            PickUp("Gamepad");

            Assert.AreEqual("Gamepad/buttonSouth", m_Prompting.IconOf("Confirm", m_Icons));
        }

        private void PickUp(string layout)
        {
            Gamepad pad = (Gamepad)InputSystem.AddDevice(layout);

            m_Prompting.Press(pad.buttonSouth);
        }
    }
}
