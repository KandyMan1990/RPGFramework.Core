using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Dialogue.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>
    /// A line holding a second's wait, typed into a label at five characters a second, ticked by hand as the Dialogue
    /// Preview ticks it, and a press asking it to finish up to its next wait.
    /// </summary>
    internal sealed class WhenAWaitIsTyped
    {
        private const float CHARACTERS_PER_SECOND = 5f;
        private const float STEP                  = 0.05f;

        private DialogueTextView m_View;

        [SetUp]
        public void SetUp()
        {
            m_View = new DialogueTextView(new Label());
        }

        [Test]
        public void ThenAPressStopsAtTheWait()
        {
            Show("Hello{Wait 1}World");

            m_View.SkipToNextWait();

            Assert.IsTrue(m_View.IsTyping);
        }

        [Test]
        public void ThenWithNoWaitLeftAPressShowsTheRest()
        {
            Show("Hello World");

            m_View.SkipToNextWait();

            Assert.IsFalse(m_View.IsTyping);
        }

        [Test]
        public void ThenTheWaitStillCounts()
        {
            Show("Hello{Wait 1}");

            m_View.SkipToNextWait();
            Tick(0.9f);

            Assert.IsTrue(m_View.IsTyping, "the wait had run out");

            Tick(0.2f);

            Assert.IsFalse(m_View.IsTyping, "the wait was still running");
        }

        [Test]
        public void ThenAPressDuringItDoesNothing()
        {
            Show("Hello{Wait 1}World");

            m_View.SkipToNextWait();
            Tick(0.5f);
            m_View.SkipToNextWait();

            // The wait's other half, then a second for "World", typed at its speed.
            Tick(1.2f);

            Assert.IsTrue(m_View.IsTyping);
        }

        [Test]
        public void ThenAWaitAtTheEndHoldsThePage()
        {
            Show("Hi{Wait 1}");

            Tick(0.6f);

            Assert.IsTrue(m_View.IsTyping, "the page counted as typed before its wait had run");

            Tick(1f);

            Assert.IsFalse(m_View.IsTyping, "the wait held the page too long");
        }

        private void Show(string line)
        {
            DialogueText text = Markup.Parse(line, out List<string> problems);

            Assert.IsEmpty(problems);

            m_View.Show(string.Empty, text);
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
