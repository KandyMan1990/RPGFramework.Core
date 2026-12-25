using NUnit.Framework;
using RPGFramework.Core.Display;
using UnityEngine;

namespace RPGFramework.Core.Tests.Display
{
    /// <summary>A work area of 1,400 lines, of which 70 are kept for a title bar.</summary>
    internal sealed class WhenASizeIsTriedAgainstTheDisplay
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

            m_Window.WorkArea = new Vector2Int(2560, 1400);
        }

        [Test]
        public void ThenOneLeavingRoomForATitleBarFits()
        {
            Assert.IsTrue(m_Display.Fits(new Vector2Int(2560, 1330)));
        }

        [Test]
        public void ThenOneTallerDoesNot()
        {
            Assert.IsFalse(m_Display.Fits(new Vector2Int(2364, 1331)));
        }

        [Test]
        public void ThenOneWiderDoesNot()
        {
            Assert.IsFalse(m_Display.Fits(new Vector2Int(2561, 720)));
        }
    }
}
