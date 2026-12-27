using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Tests.Display;
using UnityEngine;
using UnityEngine.TestTools;

namespace RPGFramework.Core.Tests.UI
{
    /// <summary>A phone with its notch at the left, turned over so that it is at the right, its screen the same size.</summary>
    internal sealed class WhenAPhoneIsTurnedOver
    {
        private const float NEAR = 0.5f;

        private FakeGameWindow m_Window;
        private DrawnFrame     m_Drawn;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            m_Window = new FakeGameWindow { SafeArea = new Rect(0.1f, 0f, 0.9f, 1f) };
            m_Drawn  = new DrawnFrame();

            yield return m_Drawn.DrawAt(1920, 1080);
            yield return m_Drawn.KeepInside(m_Window);
        }

        [TearDown]
        public void TearDown()
        {
            m_Drawn.Destroy();
        }

        [UnityTest]
        public IEnumerator ThenTheUIKeepsClearOfTheOtherSide()
        {
            m_Window.SafeArea = new Rect(0f, 0f, 0.9f, 1f);

            float end = Time.realtimeSinceStartup + 2f;

            while (m_Drawn.Frame.xMin > NEAR && Time.realtimeSinceStartup < end)
            {
                yield return null;
            }

            Assert.That(m_Drawn.Frame.xMin, Is.EqualTo(0f).Within(NEAR));
            Assert.That(m_Drawn.Frame.xMax, Is.LessThanOrEqualTo(m_Drawn.Screen.width * 0.9f + NEAR));
        }

        [Test]
        public void ThenTheUIWasClearOfItsNotch()
        {
            Assert.That(m_Drawn.Frame.xMin, Is.GreaterThanOrEqualTo(m_Drawn.Screen.width * 0.1f - NEAR));
        }
    }
}
