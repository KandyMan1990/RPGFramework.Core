using NUnit.Framework;
using RPGFramework.Core.Display;
using UnityEngine;

namespace RPGFramework.Core.Tests.Display
{
    /// <summary>From a window, after a size smaller than the display was chosen for full screen.</summary>
    internal sealed class WhenFullScreenIsTurnedOnAgain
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

            m_Display.SetFullScreen(new Vector2Int(1920, 1080));
            m_Window.Land();
            m_Display.SetWindow(new Vector2Int(1280, 720));
            m_Window.Land();
        }

        [Test]
        public void ThenItGoesBackToTheSizeChosen()
        {
            m_Display.SetFullScreen();
            m_Window.Land();

            Assert.IsTrue(m_Window.IsFullScreen);
            Assert.AreEqual(new Vector2Int(1920, 1080), m_Window.Size);
        }

        [Test]
        public void ThenADisplayThatLacksItGetsItsOwn()
        {
            m_Window.DisplaySize = new Vector2Int(3440, 1440);
            m_Window.ListedSizes = new[] { new Vector2Int(3440, 1440) };

            m_Display.SetFullScreen();
            m_Window.Land();

            Assert.AreEqual(new Vector2Int(3440, 1440), m_Window.Size);
        }
    }
}
