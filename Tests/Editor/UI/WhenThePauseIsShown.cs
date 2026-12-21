using NUnit.Framework;
using RPGFramework.Core.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.UI
{
    internal sealed class WhenThePauseIsShown
    {
        private PauseWindow m_Window;
        private Label       m_Word;

        [SetUp]
        public void SetUp()
        {
            m_Window = new PauseWindow();
            m_Word   = m_Window.Q<Label>();

            m_Window.Show("Pause", 0.3f);
        }

        [Test]
        public void ThenItShowsTheWordLit()
        {
            Assert.AreEqual("Pause", m_Word.text);
            Assert.AreEqual(DisplayStyle.Flex, m_Window.style.display.value);
            Assert.AreEqual(Visibility.Visible, m_Word.style.visibility.value);
        }

        [Test]
        public void ThenTheWordGoesOutAfterItsBlink()
        {
            m_Window.Tick(0.3f);

            Assert.AreEqual(Visibility.Hidden, m_Word.style.visibility.value);
        }

        [Test]
        public void ThenTheWindowStaysAsTheWordGoesOut()
        {
            m_Window.Tick(0.3f);

            Assert.AreEqual(DisplayStyle.Flex, m_Window.style.display.value);
            Assert.AreNotEqual(Visibility.Hidden, m_Window.style.visibility.value);
        }

        [Test]
        public void ThenTheWordComesBackAsLongAfter()
        {
            m_Window.Tick(0.3f);
            m_Window.Tick(0.3f);

            Assert.AreEqual(Visibility.Visible, m_Word.style.visibility.value);
        }

        [Test]
        public void ThenItStartsItsBlinkAgainWhenShownAgain()
        {
            m_Window.Tick(0.3f);
            m_Window.Show("Pause", 0.3f);

            Assert.AreEqual(Visibility.Visible, m_Word.style.visibility.value);
        }

        [Test]
        public void ThenALongerBlinkKeepsTheWordLitLonger()
        {
            m_Window.Show("Pause", 0.5f);
            m_Window.Tick(0.3f);

            Assert.AreEqual(Visibility.Visible, m_Word.style.visibility.value);
        }

        [Test]
        public void ThenItHides()
        {
            m_Window.Hide();

            Assert.AreEqual(DisplayStyle.None, m_Window.style.display.value);
        }
    }
}
