using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Input;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace RPGFramework.Core.Tests.Input.Prompts
{
    /// <summary>The icons Core ships, on the Panel Settings every sample's scenes use, and a pad of no family.</summary>
    internal sealed class WhenCoresOwnIconsAreUsed
    {
        private InputTestFixture m_Input;
        private DrawnPanel       m_Screen;
        private Gamepad          m_Pad;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            m_Screen = new DrawnPanel();

            yield return m_Screen.WaitUntilBuilt();

            m_Input = new PlayModeInputFixture();
            m_Input.Setup();

            m_Pad = InputSystem.AddDevice<Gamepad>();
        }

        [TearDown]
        public void TearDown()
        {
            m_Input.TearDown();
            m_Screen.Destroy();
        }

        [Test]
        public void ThenEveryButtonOfThePadHasOne()
        {
            InputControl[] buttons =
            {
                m_Pad.buttonSouth, m_Pad.buttonEast, m_Pad.buttonWest, m_Pad.buttonNorth, m_Pad.dpad, m_Pad.dpad.up, m_Pad.dpad.down,
                m_Pad.dpad.left, m_Pad.dpad.right, m_Pad.leftStick, m_Pad.rightStick, m_Pad.leftStickButton, m_Pad.rightStickButton,
                m_Pad.leftShoulder, m_Pad.rightShoulder, m_Pad.leftTrigger, m_Pad.rightTrigger, m_Pad.selectButton, m_Pad.startButton
            };

            List<string> without = new List<string>();

            for (int i = 0; i < buttons.Length; i++)
            {
                if (!ButtonIcons.TryFind(ButtonIcons.On(m_Screen.Panel), buttons[i], out string _))
                {
                    without.Add(buttons[i].path);
                }
            }

            CollectionAssert.IsEmpty(without);
        }

        [Test]
        public void ThenAKeyHasNone()
        {
            Assert.IsFalse(ButtonIcons.TryFind(ButtonIcons.On(m_Screen.Panel), InputSystem.AddDevice<Keyboard>().eKey, out string _));
        }
    }
}
