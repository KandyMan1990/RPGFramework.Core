using NUnit.Framework;
using RPGFramework.Core.Display;

namespace RPGFramework.Core.Tests.Display
{
    internal sealed class WhenTheDisplaysRateIsAskedFor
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

            m_Window.DisplayRate = 119.88d;
        }

        [Test]
        public void ThenItIsTheNearestWholeNumber()
        {
            Assert.AreEqual(120, m_Display.DisplayRate);
        }

        [Test]
        public void ThenOneThatCannotBeToldIsZero()
        {
            m_Window.DisplayRate = double.NaN;

            Assert.AreEqual(0, m_Display.DisplayRate);
        }
    }
}
