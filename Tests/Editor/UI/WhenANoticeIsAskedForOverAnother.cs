using NUnit.Framework;
using RPGFramework.Core.Tests.Dialogue;
using RPGFramework.Core.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.UI
{
    /// <summary>Three potions received, and before that line has gone, a page added to the journal.</summary>
    internal sealed class WhenANoticeIsAskedForOverAnother
    {
        private FakeDialogueWords m_Words;
        private NoticeLine        m_Line;

        [SetUp]
        public void SetUp()
        {
            m_Words = new FakeDialogueWords();
            m_Line  = new NoticeLine(new MarkedUpLabels(m_Words).Service, new FakeNoticeStore());

            m_Line.Show("Received {Name} × {Amount}", "Potion", 3);
            m_Line.Tick(1f);
            m_Line.Show("Added to the journal: {Name}, {Var Money}", "Arrival", 0);
        }

        [Test]
        public void ThenTheFirstStays()
        {
            Assert.AreEqual("Received Potion × 3", Text());
        }

        [Test]
        public void ThenTheOtherFollowsIt()
        {
            m_Line.Tick(2f);

            Assert.AreEqual("Added to the journal: Arrival, 1,500", Text());
            Assert.AreEqual(DisplayStyle.Flex, m_Line.style.display.value);
        }

        [Test]
        public void ThenTheOtherHasItsWholeTime()
        {
            m_Line.Tick(2f);
            m_Line.Tick(2.9f);

            Assert.AreEqual(DisplayStyle.Flex, m_Line.style.display.value);

            m_Line.Tick(0.2f);

            Assert.AreEqual(DisplayStyle.None, m_Line.style.display.value);
        }

        [Test]
        public void ThenTheOthersWordsAreThoseItWasAskedForWith()
        {
            m_Words.Money = 20;
            m_Line.Tick(2f);

            Assert.AreEqual("Added to the journal: Arrival, 1,500", Text());
        }

        [Test]
        public void ThenHidingThemForgetsTheOtherToo()
        {
            m_Line.HideAll();

            Assert.AreEqual(DisplayStyle.None, m_Line.style.display.value);

            m_Line.Tick(3f);

            Assert.AreEqual(DisplayStyle.None, m_Line.style.display.value);
        }

        private string Text()
        {
            return m_Line.Q<MarkupLabel>().text;
        }
    }
}
