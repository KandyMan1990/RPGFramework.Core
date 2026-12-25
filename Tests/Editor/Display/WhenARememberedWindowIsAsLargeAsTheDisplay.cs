using NUnit.Framework;
using RPGFramework.Core.Display;

namespace RPGFramework.Core.Tests.Display
{
    internal sealed class WhenARememberedWindowIsAsLargeAsTheDisplay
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

            m_Display.Start(FrameRates.VSYNC);
        }

        [Test]
        public void ThenItIsLeftAsItWas()
        {
            Assert.AreEqual(0, m_Window.Asked);
        }
    }
}
