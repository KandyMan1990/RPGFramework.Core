using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Input;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.TestTools;

namespace RPGFramework.Core.Tests.Input.Rebinding
{
    /// <summary>
    /// The list of the player's controls, on a screen with icons for any pad's south button and one family's own, a pad of
    /// no family connected.
    /// </summary>
    internal sealed class WhenTheControlsAreListedWithIcons
    {
        private Rebinding     m_Rebinding;
        private ButtonSprites m_Icons;
        private DrawnPanel    m_Screen;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            m_Icons  = new ButtonSprites("Gamepad/buttonSouth", "DualShockGamepad/buttonSouth");
            m_Screen = new DrawnPanel(m_Icons);

            yield return m_Screen.WaitUntilBuilt();

            m_Rebinding = new Rebinding("<Keyboard>/r");
            m_Rebinding.Press(m_Rebinding.Keyboard.eKey);
        }

        [TearDown]
        public void TearDown()
        {
            m_Rebinding.Destroy();
            m_Screen.Destroy();
            m_Icons.Destroy();
        }

        [Test]
        public void ThenAPadsButtonIsItsIcon()
        {
            Assert.AreEqual("<sprite name=\"Gamepad/buttonSouth\">", TextOf(m_Rebinding.Confirm, Rebinding.GAMEPAD));
        }

        [Test]
        public void ThenOneWithoutAnIconIsNamed()
        {
            Assert.AreEqual("B", TextOf(m_Rebinding.Cancel, Rebinding.GAMEPAD));
        }

        [Test]
        public void ThenAKeyIsNamed()
        {
            Assert.AreEqual("E", TextOf(m_Rebinding.Confirm, Rebinding.KEYBOARD));
        }

        [Test]
        public void ThenItIsTheFamilysOnceThePlayerTurnsToAPadOfIt()
        {
            m_Rebinding.Press(InputSystem.AddDevice<DualShockGamepad>().buttonSouth);

            Assert.AreEqual("<sprite name=\"DualShockGamepad/buttonSouth\">", TextOf(m_Rebinding.Confirm, Rebinding.GAMEPAD));
        }

        [Test]
        public void ThenItIsStillAnIconWithNoPadConnected()
        {
            InputSystem.RemoveDevice(Gamepad.current);

            Assert.AreEqual("<sprite name=\"Gamepad/buttonSouth\">", TextOf(m_Rebinding.Confirm, Rebinding.GAMEPAD));
        }

        private string TextOf(RebindableControl control, string scheme)
        {
            return m_Rebinding.Service.ControlText(control, scheme, m_Screen.Panel);
        }
    }
}
