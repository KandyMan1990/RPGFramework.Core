using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace RPGFramework.Core.Tests.UI
{
    /// <summary>An ultrawide screen, 21 by 9.</summary>
    internal sealed class WhenTheScreenIsWiderThanTheLayouts
    {
        private DrawnFrame m_Drawn;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            m_Drawn = new DrawnFrame();

            yield return m_Drawn.DrawAt(2560, 1080);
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
        public void ThenAUnitIsNeverSmallerThanTheHeightAllows()
        {
            Assert.That(m_Drawn.Screen.height, Is.EqualTo(1080f).Within(0.5f));
        }
    }
}
