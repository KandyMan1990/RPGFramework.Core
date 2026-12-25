using NUnit.Framework;
using RPGFramework.Core.Display;
using UnityEngine;

namespace RPGFramework.Core.Tests.Display
{
    /// <summary>A size for each rate the display has, and the display's own left out.</summary>
    internal sealed class WhenTheMachineListsASizeTwice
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

            m_Window.ListedSizes = new[] { new Vector2Int(1920, 1080), new Vector2Int(1280, 720), new Vector2Int(1920, 1080) };
        }

        [Test]
        public void ThenEachIsOfferedOnceSmallestFirst()
        {
            CollectionAssert.AreEqual(new[] { new Vector2Int(1280, 720), new Vector2Int(1920, 1080), new Vector2Int(2560, 1440) }, m_Display.GetFullScreenSizes());
        }
    }
}
