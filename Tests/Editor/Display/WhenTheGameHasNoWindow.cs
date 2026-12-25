using NUnit.Framework;
using RPGFramework.Core.Display;
using UnityEngine;

namespace RPGFramework.Core.Tests.Display
{
    /// <summary>A console, whose quality levels decide the frame rate.</summary>
    internal sealed class WhenTheGameHasNoWindow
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

            m_Window.Exists = false;
            m_Window.Size   = new Vector2Int(1600, 900);
            m_Quality.StartAt(FakeGameQuality.QUALITY);

            m_Display.Start(60);
        }

        [Test]
        public void ThenNothingIsAskedOfOne()
        {
            Assert.AreEqual(0, m_Window.Asked);
        }

        [Test]
        public void ThenTheLevelsOwnPaceStands()
        {
            Assert.AreEqual(2, m_Quality.VSyncCount);
            Assert.AreEqual(IGameQuality.NO_CAP, m_Quality.Cap);
        }

        [Test]
        public void ThenAnotherLevelBringsItsOwn()
        {
            m_Display.SetLevel(FakeGameQuality.PERFORMANCE);

            Assert.AreEqual(1, m_Quality.VSyncCount);
            Assert.AreEqual(IGameQuality.NO_CAP, m_Quality.Cap);
        }
    }
}
