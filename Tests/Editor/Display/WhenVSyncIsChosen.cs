using NUnit.Framework;
using RPGFramework.Core.Display;

namespace RPGFramework.Core.Tests.Display
{
    /// <summary>After a cap, on a level that waits for no refresh of its own.</summary>
    internal sealed class WhenVSyncIsChosen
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

            m_Display.Start(30);
            m_Display.SetFrameRate(FrameRates.VSYNC);
        }

        [Test]
        public void ThenAFrameWaitsForOneRefresh()
        {
            Assert.AreEqual(1, m_Quality.VSyncCount);
        }

        [Test]
        public void ThenNothingCapsIt()
        {
            Assert.AreEqual(IGameQuality.NO_CAP, m_Quality.Cap);
        }
    }
}
