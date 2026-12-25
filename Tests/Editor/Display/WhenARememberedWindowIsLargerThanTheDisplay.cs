using NUnit.Framework;
using RPGFramework.Core.Display;
using UnityEngine;

namespace RPGFramework.Core.Tests.Display
{
    /// <summary>A window remembered from a larger display than the 2560 by 1440 one the game starts on.</summary>
    internal sealed class WhenARememberedWindowIsLargerThanTheDisplay
    {
        private FakeGameWindow  m_Window;
        private FakeGameQuality m_Quality;
        private IDisplayService m_Display;

        [SetUp]
        public void SetUp()
        {
            m_Window  = new FakeGameWindow();
            m_Quality = new FakeGameQuality();
            m_Display = new DisplayService(m_Window, m_Quality);

            m_Window.IsFullScreen = false;
            m_Window.Size         = new Vector2Int(3840, 2160);

            m_Display.Start(FrameRates.VSYNC);
            m_Window.Land();
        }

        [Test]
        public void ThenTheGameFillsTheScreen()
        {
            Assert.IsTrue(m_Window.IsFullScreen);
        }

        [Test]
        public void ThenItIsDrawnAtTheDisplaysOwnSize()
        {
            Assert.AreEqual(m_Window.DisplaySize, m_Window.Size);
        }
    }
}
