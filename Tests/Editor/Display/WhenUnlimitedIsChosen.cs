using NUnit.Framework;
using RPGFramework.Core.Display;

namespace RPGFramework.Core.Tests.Display
{
    internal sealed class WhenUnlimitedIsChosen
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
            m_Display.Start(60);
            m_Display.SetFrameRate(FrameRates.UNLIMITED);
        }

        [Test]
        public void ThenNothingCapsIt()
        {
            Assert.AreEqual(IGameQuality.NO_CAP, m_Quality.Cap);
        }

        [Test]
        public void ThenNoRefreshIsWaitedFor()
        {
            Assert.AreEqual(0, m_Quality.VSyncCount);
        }
    }
}
