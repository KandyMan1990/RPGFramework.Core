using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Tests.Dialogue;
using RPGFramework.Core.Tests.Input;
using RPGFramework.Core.UI;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace RPGFramework.Core.Tests.UI
{
    /// <summary>
    /// A help line naming confirm, on a screen with Core's own icons, which are a pad's and no key's, the player on the pad
    /// and then on the keyboard.
    /// </summary>
    internal sealed class WhenAMarkupLabelIsDrawn
    {
        private const string ICON   = "<sprite name=\"Gamepad/buttonSouth\">";
        private const int    FRAMES = 60;

        private Input.Rebinding.Rebinding m_Input;
        private DrawnPanel                m_Screen;
        private MarkupLabel               m_Label;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            m_Screen = new DrawnPanel();

            yield return m_Screen.WaitUntilBuilt();

            m_Input = new Input.Rebinding.Rebinding("<Keyboard>/r");
            m_Input.Press(Gamepad.current.buttonSouth);

            m_Label = new MarkupLabel { markup = "{Button Confirm} to go on" };

            m_Label.Read(null, m_Input.Prompts, new FakeDialogueWords());
            m_Screen.Panel.visualTree.Add(m_Label);
        }

        [TearDown]
        public void TearDown()
        {
            m_Label.RemoveFromHierarchy();
            m_Input.Destroy();
            m_Screen.Destroy();
        }

        [Test]
        public void ThenAPadsButtonIsItsIcon()
        {
            StringAssert.Contains(ICON, m_Label.text);
        }

        [UnityTest]
        public IEnumerator ThenItIsNamedOnceThePlayerTurnsToTheKeyboard()
        {
            m_Input.Press(m_Input.Keyboard.eKey);

            for (int frame = 0; frame < FRAMES && m_Label.text.Contains(ICON); frame++)
            {
                yield return null;
            }

            Assert.AreEqual("E to go on", m_Label.text);
        }

        [UnityTest]
        public IEnumerator ThenItIsAnIconAgainOnceTheyTurnBack()
        {
            m_Input.Press(m_Input.Keyboard.eKey);

            for (int frame = 0; frame < FRAMES && m_Label.text.Contains(ICON); frame++)
            {
                yield return null;
            }

            m_Input.Press(Gamepad.current.buttonSouth);

            for (int frame = 0; frame < FRAMES && !m_Label.text.Contains(ICON); frame++)
            {
                yield return null;
            }

            StringAssert.Contains(ICON, m_Label.text);
        }
    }
}
