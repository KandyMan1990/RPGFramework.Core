using NUnit.Framework;
using RPGFramework.Core.Display;
using UnityEngine;

namespace RPGFramework.Core.Tests.Display
{
    /// <summary>From full screen, the change not landed yet.</summary>
    internal sealed class WhenAWindowIsAskedFor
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

            m_Display.SetWindow(new Vector2Int(1280, 720));
        }

        [Test]
        public void ThenItIsSaidToBeThereAtOnce()
        {
            Assert.IsFalse(m_Display.IsFullScreen);
            Assert.AreEqual(new Vector2Int(1280, 720), m_Display.Size);
        }

        [Test]
        public void ThenItIsThereOnceItLands()
        {
            m_Window.Land();

            Assert.IsFalse(m_Display.IsFullScreen);
            Assert.AreEqual(new Vector2Int(1280, 720), m_Display.Size);
        }

        [Test]
        public void ThenWhatTheMachineMakesOfItIsSaid()
        {
            m_Window.IsFullScreen = false;
            m_Window.Size         = new Vector2Int(1280, 700);

            Assert.AreEqual(new Vector2Int(1280, 700), m_Display.Size);
        }

        [Test]
        public void ThenOneTheMachineNeverMakesIsNotClaimedForGood()
        {
            m_Window.Seconds = 1d;

            Assert.IsTrue(m_Display.IsFullScreen);
            Assert.AreEqual(m_Window.DisplaySize, m_Display.Size);
        }

        [Test]
        public void ThenAChangeBackByThePlayerIsFollowed()
        {
            m_Window.Land();
            m_Window.IsFullScreen = true;
            m_Window.Size         = m_Window.DisplaySize;
            m_Window.Seconds      = 1d;

            Assert.IsTrue(m_Display.IsFullScreen);
            Assert.AreEqual(m_Window.DisplaySize, m_Display.Size);
        }
    }
}
