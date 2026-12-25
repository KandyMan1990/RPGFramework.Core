using NUnit.Framework;
using RPGFramework.Core.Display;
using UnityEngine;

namespace RPGFramework.Core.Tests.Display
{
    /// <summary>The player's own choice of an earlier session.</summary>
    internal sealed class WhenFullScreenIsRememberedAtAListedSize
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

            m_Window.Size = new Vector2Int(1920, 1080);

            m_Display.Start(FrameRates.VSYNC);
        }

        [Test]
        public void ThenItIsLeftAsItWas()
        {
            Assert.AreEqual(0, m_Window.Asked);
        }

        [Test]
        public void ThenFullScreenComesBackToIt()
        {
            m_Display.SetWindow(new Vector2Int(1280, 720));
            m_Window.Land();
            m_Display.SetFullScreen();
            m_Window.Land();

            Assert.AreEqual(new Vector2Int(1920, 1080), m_Window.Size);
        }
    }
}
