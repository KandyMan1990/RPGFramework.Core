using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Dialogue.UI;
using RPGFramework.Hashing;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>
    /// A line with a mark typed into a label at five characters a second, ticked by hand, asked now and then whether the
    /// typing has passed it, as a script waiting for it asks.
    /// </summary>
    internal sealed class WhenAMarkIsTyped
    {
        private const float CHARACTERS_PER_SECOND = 5f;
        private const float STEP                  = 0.05f;

        private static readonly ulong m_Slam = Fnv1a64.Hash("Slam");
        private static readonly ulong m_Bell = Fnv1a64.Hash("Bell");

        private DialogueTextView m_View;

        [SetUp]
        public void SetUp()
        {
            m_View = new DialogueTextView(new Label());
        }

        [Test]
        public void ThenItIsPassedAsTheTypingGetsThere()
        {
            Show("Hello{Mark Slam}World");

            Tick(0.8f);

            Assert.IsFalse(m_View.HasPassed(m_Slam), "four characters in");

            Tick(0.3f);

            Assert.IsTrue(m_View.HasPassed(m_Slam), "five characters in");
            Assert.IsTrue(m_View.IsTyping, "the rest was still to type");
        }

        [Test]
        public void ThenOneAtTheStartIsPassedAsThePageShows()
        {
            Show("{Mark Slam}Hello");

            Assert.IsTrue(m_View.HasPassed(m_Slam));
        }

        [Test]
        public void ThenOneBeforeAWaitIsPassedAsTheWaitBegins()
        {
            Show("Hi{Mark Slam}{Wait 1}there");

            Tick(0.6f);

            Assert.IsTrue(m_View.HasPassed(m_Slam));
        }

        [Test]
        public void ThenOneAfterAWaitIsPassedOnceItHasRun()
        {
            Show("Hi{Wait 1}{Mark Slam}there");

            Tick(1f);

            Assert.IsFalse(m_View.HasPassed(m_Slam), "the wait was still running");

            Tick(0.6f);

            Assert.IsTrue(m_View.HasPassed(m_Slam), "the wait had run");
        }

        [Test]
        public void ThenOneAfterAnInstantRunIsPassedWithIt()
        {
            Show("{Instant}Hello, all of you.{/Instant}{Mark Slam} Goodbye.");

            Tick(0.1f);

            Assert.IsTrue(m_View.HasPassed(m_Slam));
        }

        [Test]
        public void ThenAPressThatFinishesTheTypingPassesEveryOne()
        {
            Show("Hello {Mark Slam}to {Mark Bell}you");

            m_View.SkipToNextWait();

            Assert.IsTrue(m_View.HasPassed(m_Slam), "the first");
            Assert.IsTrue(m_View.HasPassed(m_Bell), "the second");
        }

        [Test]
        public void ThenAPressStoppedByAWaitPassesOnlyThoseBeforeIt()
        {
            Show("Hello {Mark Slam}{Wait 1}{Mark Bell}you");

            m_View.SkipToNextWait();

            Assert.IsTrue(m_View.HasPassed(m_Slam), "the one before the wait");
            Assert.IsFalse(m_View.HasPassed(m_Bell), "the one after it");
        }

        [Test]
        public void ThenItStaysPassedOnceThePageIsTurned()
        {
            Show("Hello{Mark Slam}");
            m_View.SkipToEnd();

            Show("Goodbye");

            Assert.IsTrue(m_View.HasPassed(m_Slam));
        }

        [Test]
        public void ThenOneOnThePageTurnedToIsNotPassedYet()
        {
            Show("Hello");
            m_View.SkipToEnd();

            Show("Goodbye{Mark Slam}");

            Assert.IsFalse(m_View.HasPassed(m_Slam));
        }

        [Test]
        public void ThenItStaysPassedAsThePageIsReadAgainLonger()
        {
            Show("E {Mark Slam}to look.");
            Tick(0.5f);

            // The player picks up a pad, whose button has a longer name, so the mark is further on than the typing is.
            m_View.Replace(Parse("Triangle {Mark Slam}to look."));
            Tick(STEP);

            Assert.IsTrue(m_View.HasPassed(m_Slam));
        }

        [Test]
        public void ThenOneTheLineLacksIsNeverPassed()
        {
            Show("Hello{Mark Slam}");
            m_View.SkipToEnd();

            Assert.IsFalse(m_View.HasPassed(m_Bell));
        }

        private void Show(string line)
        {
            m_View.Show(Parse(line));
        }

        private static DialogueText Parse(string line)
        {
            DialogueText text = Markup.Parse(line, out List<string> problems);

            Assert.IsEmpty(problems);

            return text;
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
