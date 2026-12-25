using NUnit.Framework;
using RPGFramework.Core.Display;
using UnityEngine;

namespace RPGFramework.Core.Tests.Display
{
    /// <summary>A full screen drawn at the size of the window it was left from.</summary>
    internal sealed class WhenFullScreenIsRememberedAtASizeNotListed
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

            m_Window.Size = new Vector2Int(1600, 900);

            m_Display.Start(FrameRates.VSYNC);
            m_Window.Land();
        }

        [Test]
        public void ThenItIsDrawnAtTheDisplaysOwnSize()
        {
            Assert.IsTrue(m_Window.IsFullScreen);
            Assert.AreEqual(m_Window.DisplaySize, m_Window.Size);
        }
    }
}
