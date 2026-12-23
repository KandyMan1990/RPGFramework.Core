using NUnit.Framework;
using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Dialogue.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>A line naming confirm, first on E and then on Cross, ticked by hand at ten characters a second.</summary>
    internal sealed class WhenAButtonChangesAsAPageTypes
    {
        private const string LINE                  = "Press {Button Confirm} to go on.";
        private const string SPEAKER               = "Guard";
        private const float  CHARACTERS_PER_SECOND = 10f;
        private const float  STEP                  = 0.05f;

        private Label            m_Label;
        private DialogueTextView m_View;

        [SetUp]
        public void SetUp()
        {
            m_Label = new Label();
            m_View  = new DialogueTextView(m_Label);

            m_View.Show(Read("E"));
        }

        [Test]
        public void ThenTheNewNameIsShown()
        {
            m_View.Replace(Read("Cross"));

            Assert.AreEqual("Guard\nPress Cross to go on.", m_Label.text);
        }

        [Test]
        public void ThenTheTypingCarriesOn()
        {
            // 17 characters, 12 of them typed, then 21 of which 9 are left.
            Tick(1.2f);
            m_View.Replace(Read("Cross"));

            Tick(0.8f);
            Assert.IsTrue(m_View.IsTyping, "the rest was shown at once");

            Tick(0.3f);
            Assert.IsFalse(m_View.IsTyping, "the line was typed again from its start");
        }

        [Test]
        public void ThenALineAlreadyTypedStaysSo()
        {
            m_View.SkipToEnd();

            m_View.Replace(Read("Cross"));

            Assert.IsFalse(m_View.IsTyping);
        }

        private static DialogueText Read(string confirm)
        {
            DialogueMarkupContext context = new DialogueMarkupContext(null, null, new FakeButtonNames(confirm), null, new FakeDialogueWords());

            return DialogueMarkup.Parse(new DialoguePage(SPEAKER, LINE, false), context, null);
        }

        private void Tick(float seconds)
        {
            for (float ticked = 0f; ticked < seconds; ticked += STEP)
            {
                m_View.Tick(STEP, CHARACTERS_PER_SECOND);
            }
        }
    }
}
