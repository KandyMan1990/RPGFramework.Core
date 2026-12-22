using NUnit.Framework;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;

namespace RPGFramework.Core.Tests.Input.Rebinding
{
    /// <summary>A pad of no family connected first, and a second, whose south button is a cross, that the player picks up.</summary>
    internal sealed class WhenTwoPadsAreConnected
    {
        private Rebinding m_Rebinding;

        [SetUp]
        public void SetUp()
        {
            m_Rebinding = new Rebinding("<Keyboard>/r");

            m_Rebinding.Press(InputSystem.AddDevice<DualShockGamepad>().buttonSouth);
        }

        [TearDown]
        public void TearDown()
        {
            m_Rebinding.Destroy();
        }

        [Test]
        public void ThenAMessageNamesTheButtonOfTheOneInUse()
        {
            m_Rebinding.Prompts.TryGetName("Confirm", out string name);

            Assert.AreEqual("Cross", name);
        }

        [Test]
        public void ThenSoDoesTheListOfControls()
        {
            Assert.AreEqual("Cross", m_Rebinding.Service.ControlText(m_Rebinding.Confirm, Rebinding.GAMEPAD, null));
        }

        [Test]
        public void ThenTheListsKeysAreStillTheKeyboards()
        {
            Assert.AreEqual("E", m_Rebinding.Service.ControlText(m_Rebinding.Confirm, Rebinding.KEYBOARD, null));
        }
    }
}
