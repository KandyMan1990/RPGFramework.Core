using NUnit.Framework;
using RPGFramework.Core.Display;

namespace RPGFramework.Core.Tests.Display
{
    internal sealed class WhenALevelWaitsForTwoRefreshes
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

            m_Quality.StartAt(FakeGameQuality.QUALITY);
            m_Display.Start(FrameRates.VSYNC);
        }

        [Test]
        public void ThenVSyncKeepsThem()
        {
            Assert.AreEqual(2, m_Quality.VSyncCount);
        }

        [Test]
        public void ThenTheyComeBackAfterACap()
        {
            m_Display.SetFrameRate(60);
            m_Display.SetFrameRate(FrameRates.VSYNC);

            Assert.AreEqual(2, m_Quality.VSyncCount);
        }
    }
}
