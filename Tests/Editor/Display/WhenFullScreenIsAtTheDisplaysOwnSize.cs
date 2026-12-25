using NUnit.Framework;
using RPGFramework.Core.Display;
using UnityEngine;

namespace RPGFramework.Core.Tests.Display
{
    /// <summary>Then a window, moved to a larger display that lists the first one's size too.</summary>
    internal sealed class WhenFullScreenIsAtTheDisplaysOwnSize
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

            m_Display.Start(FrameRates.VSYNC);
            m_Display.SetWindow(new Vector2Int(1280, 720));
            m_Window.Land();

            m_Window.DisplaySize = new Vector2Int(3840, 2160);
            m_Window.ListedSizes = new[] { new Vector2Int(2560, 1440), new Vector2Int(3840, 2160) };

            m_Display.SetFullScreen();
            m_Window.Land();
        }

        [Test]
        public void ThenItFollowsTheDisplay()
        {
            Assert.AreEqual(new Vector2Int(3840, 2160), m_Window.Size);
        }
    }
}
