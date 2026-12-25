using NUnit.Framework;
using RPGFramework.Core.Display;

namespace RPGFramework.Core.Tests.Display
{
    /// <summary>A cap set in it, which wrote over its own two refreshes, then vsync chosen in another.</summary>
    internal sealed class WhenALevelIsReturnedTo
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
            m_Display.Start(60);
            m_Display.SetLevel(FakeGameQuality.LOW);
            m_Display.SetFrameRate(FrameRates.VSYNC);
            m_Display.SetLevel(FakeGameQuality.QUALITY);
        }

        [Test]
        public void ThenItIsTheLevelInUse()
        {
            Assert.AreEqual(FakeGameQuality.QUALITY, m_Display.Level);
        }

        [Test]
        public void ThenItWaitsForItsOwnTwoAgain()
        {
            Assert.AreEqual(2, m_Quality.VSyncCount);
        }
    }
}
