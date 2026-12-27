using NUnit.Framework;
using RPGFramework.Core.Tests.Dialogue;
using RPGFramework.Core.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.UI
{
    internal sealed class WhenANoticesTimeRunsOut
    {
        private FakeNoticeStore m_Notices;
        private NoticeLine      m_Line;

        [SetUp]
        public void SetUp()
        {
            m_Notices = new FakeNoticeStore();
            m_Line    = new NoticeLine(new MarkedUpLabels(new FakeDialogueWords()).Service, m_Notices);

            m_Line.Show("Saved", null, 0);
        }

        [Test]
        public void ThenItWasShownUntilThen()
        {
            m_Line.Tick(2.9f);

            Assert.AreEqual(DisplayStyle.Flex, m_Line.style.display.value);
            Assert.AreEqual("Saved", m_Line.Q<MarkupLabel>().text);
        }

        [Test]
        public void ThenItGoes()
        {
            m_Line.Tick(3f);

            Assert.AreEqual(DisplayStyle.None, m_Line.style.display.value);
            Assert.IsNull(m_Line.Q<MarkupLabel>());
        }

        [Test]
        public void ThenALaterOneIsShownAtOnce()
        {
            m_Line.Tick(3f);
            m_Line.Show("Saved again", null, 0);

            Assert.AreEqual(DisplayStyle.Flex, m_Line.style.display.value);
            Assert.AreEqual("Saved again", m_Line.Q<MarkupLabel>().text);
        }

        [Test]
        public void ThenALaterOneStaysAsLongAsTheGameNowSays()
        {
            m_Line.Tick(3f);
            m_Notices.Seconds = 1f;
            m_Line.Show("Saved again", null, 0);
            m_Line.Tick(1f);

            Assert.AreEqual(DisplayStyle.None, m_Line.style.display.value);
        }
    }
}
