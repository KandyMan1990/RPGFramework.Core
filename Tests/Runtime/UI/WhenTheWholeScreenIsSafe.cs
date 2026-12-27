using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Tests.Display;
using UnityEngine;
using UnityEngine.TestTools;

namespace RPGFramework.Core.Tests.UI
{
    /// <summary>A computer's screen, all of it seen, and a UI that pads its own root.</summary>
    internal sealed class WhenTheWholeScreenIsSafe
    {
        private const float PADDING = 20f;

        private FakeGameWindow m_Window;
        private DrawnFrame     m_Drawn;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            m_Window = new FakeGameWindow { SafeArea = new Rect(0f, 0f, 1f, 1f) };
            m_Drawn  = new DrawnFrame();

            yield return m_Drawn.DrawAt(1920, 1080);

            m_Drawn.Root.style.paddingLeft = PADDING;

            yield return m_Drawn.KeepInside(m_Window);
        }

        [TearDown]
        public void TearDown()
        {
            m_Drawn.Destroy();
        }

        [Test]
        public void ThenTheUIsOwnPaddingIsKept()
        {
            Assert.That(m_Drawn.Root.resolvedStyle.paddingLeft, Is.EqualTo(PADDING));
        }

        [Test]
        public void ThenTheUIIsNotScaled()
        {
            Assert.That(m_Drawn.Settings.scale, Is.EqualTo(1f));
        }
    }
}
