using NUnit.Framework;
using RPGFramework.Core.Display;

namespace RPGFramework.Core.Tests.Display
{
    internal sealed class WhenACapIsChosen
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

            m_Quality.StartAt(FakeGameQuality.PERFORMANCE);
            m_Display.Start(FrameRates.VSYNC);
            m_Display.SetFrameRate(60);
        }

        [Test]
        public void ThenItIsTheCap()
        {
            Assert.AreEqual(60, m_Quality.Cap);
        }

        [Test]
        public void ThenNoRefreshIsWaitedForAsUnityWouldIgnoreIt()
        {
            Assert.AreEqual(0, m_Quality.VSyncCount);
        }

        [Test]
        public void ThenItOutlivesAChangeOfLevel()
        {
            m_Display.SetLevel(FakeGameQuality.QUALITY);

            Assert.AreEqual(60, m_Quality.Cap);
            Assert.AreEqual(0, m_Quality.VSyncCount);
        }
    }
}
