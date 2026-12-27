using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Tests.Display;
using UnityEngine;
using UnityEngine.TestTools;

namespace RPGFramework.Core.Tests.UI
{
    /// <summary>A television that may cut a twentieth off each edge.</summary>
    internal sealed class WhenTheScreenHasASafeArea
    {
        private const float NEAR = 0.5f;

        private FakeGameWindow m_Window;
        private DrawnFrame     m_Drawn;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            m_Window = new FakeGameWindow { SafeArea = new Rect(0.05f, 0.05f, 0.9f, 0.9f) };
            m_Drawn  = new DrawnFrame();

            yield return m_Drawn.DrawAt(1920, 1080);
            yield return m_Drawn.KeepInside(m_Window);
        }

        [TearDown]
        public void TearDown()
        {
            m_Drawn.Destroy();
        }

        [Test]
        public void ThenTheFrameIsInsideIt()
        {
            Rect screen = m_Drawn.Screen;
            Rect frame  = m_Drawn.Frame;

            Assert.That(frame.xMin, Is.GreaterThanOrEqualTo(screen.width  * 0.05f - NEAR));
            Assert.That(frame.yMin, Is.GreaterThanOrEqualTo(screen.height * 0.05f - NEAR));
            Assert.That(frame.xMax, Is.LessThanOrEqualTo(screen.width  * 0.95f + NEAR));
            Assert.That(frame.yMax, Is.LessThanOrEqualTo(screen.height * 0.95f + NEAR));
        }

        [Test]
        public void ThenTheFrameIsStillTheLayoutsSize()
        {
            Assert.That(m_Drawn.Frame.width,  Is.EqualTo(1920f).Within(NEAR));
            Assert.That(m_Drawn.Frame.height, Is.EqualTo(1080f).Within(NEAR));
        }

        [Test]
        public void ThenAnAbsoluteElementFillsTheScreen()
        {
            Assert.That((m_Drawn.Backdrop.min - m_Drawn.Screen.min).magnitude, Is.LessThan(NEAR));
            Assert.That((m_Drawn.Backdrop.max - m_Drawn.Screen.max).magnitude, Is.LessThan(NEAR));
        }
    }
}
