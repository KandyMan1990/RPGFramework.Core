using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RPGFramework.Core.Tests.Input.Prompts
{
    /// <summary>A player who has pressed a key, with a pad and a mouse connected.</summary>
    internal sealed class WhenThePlayerChangesDevice
    {
        private Prompting m_Prompting;
        private Gamepad   m_Pad;
        private Mouse     m_Mouse;

        [SetUp]
        public void SetUp()
        {
            m_Prompting = new Prompting();
            m_Pad       = InputSystem.AddDevice<Gamepad>();
            m_Mouse     = InputSystem.AddDevice<Mouse>();

            m_Prompting.Press(m_Prompting.Keyboard.eKey);
            m_Prompting.ForgetChanges();
        }

        [TearDown]
        public void TearDown()
        {
            m_Prompting.Destroy();
        }

        [Test]
        public void ThenAButtonIsThePadsOnceItIsPressed()
        {
            m_Prompting.Press(m_Pad.buttonSouth);

            Assert.AreEqual("A", m_Prompting.NameOf("Confirm"));
        }

        [Test]
        public void ThenADirectionIsThePadsStick()
        {
            m_Prompting.Press(m_Pad.buttonSouth);

            Assert.AreEqual("LS", m_Prompting.NameOf("Movement up"));
        }

        [Test]
        public void ThenItIsSaidOnce()
        {
            m_Prompting.Press(m_Pad.buttonSouth);
            m_Prompting.Press(m_Pad.buttonSouth);

            Assert.AreEqual(1, m_Prompting.Changes);
        }

        [Test]
        public void ThenMovingThePadsStickIsEnough()
        {
            m_Prompting.Input.Set(m_Pad.leftStick, Vector2.up);

            Assert.AreEqual("A", m_Prompting.NameOf("Confirm"));
        }

        [Test]
        public void ThenAStickDriftingAtRestIsNot()
        {
            m_Prompting.Input.Set(m_Pad.leftStick, new Vector2(0.05f, 0f));

            Assert.AreEqual("E", m_Prompting.NameOf("Confirm"));
        }

        [Test]
        public void ThenMovingTheMouseIsNot()
        {
            m_Prompting.Press(m_Pad.buttonSouth);
            m_Prompting.Input.Set(m_Mouse.position, new Vector2(100f, 100f));

            Assert.AreEqual("A", m_Prompting.NameOf("Confirm"));
        }

        [Test]
        public void ThenUnpluggingThePadGivesTheKeyboardsBack()
        {
            m_Prompting.Press(m_Pad.buttonSouth);
            m_Prompting.ForgetChanges();

            InputSystem.RemoveDevice(m_Pad);

            Assert.AreEqual("E", m_Prompting.NameOf("Confirm"));
            Assert.Greater(m_Prompting.Changes, 0, "a message showing the pad's was not told");
        }
    }
}
