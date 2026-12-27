using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace RPGFramework.Core.Tests.UI
{
    /// <summary>A handheld's screen, 16 by 10, smaller than the layouts are drawn for.</summary>
    internal sealed class WhenTheScreenIsTallerThanTheLayouts
    {
        private DrawnFrame m_Drawn;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            m_Drawn = new DrawnFrame();

            yield return m_Drawn.DrawAt(1280, 800);
        }

        [TearDown]
        public void TearDown()
        {
            m_Drawn.Destroy();
        }

        [Test]
        public void ThenTheFrameIsInTheMiddle()
        {
            Assert.That(m_Drawn.Frame.center.x, Is.EqualTo(m_Drawn.Screen.center.x).Within(0.5f));
            Assert.That(m_Drawn.Frame.center.y, Is.EqualTo(m_Drawn.Screen.center.y).Within(0.5f));
        }

        [Test]
        public void ThenTheFrameIsTheLayoutsSize()
        {
            Assert.That(m_Drawn.Frame.width,  Is.EqualTo(1920f).Within(0.5f));
            Assert.That(m_Drawn.Frame.height, Is.EqualTo(1080f).Within(0.5f));
        }

        [Test]
        public void ThenAUnitIsNeverSmallerThanTheWidthAllows()
        {
            Assert.That(m_Drawn.Screen.width, Is.EqualTo(1920f).Within(0.5f));
        }
    }
}
