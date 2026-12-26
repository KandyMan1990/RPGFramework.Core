using NUnit.Framework;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>A game's own window layout: Core's, with the element for another page added as the README says.</summary>
    internal sealed class WhenAWindowsLayoutHasAnArrow
    {
        private const string LAYOUT = "Packages/com.rpgframework.core/Tests/Editor/Dialogue/WindowWithAnArrow.uxml";

        private LaidOutWindow m_LaidOut;

        [SetUp]
        public void SetUp()
        {
            m_LaidOut = new LaidOutWindow(LAYOUT);
        }

        [TearDown]
        public void TearDown()
        {
            m_LaidOut.Window.Destroy();
        }

        [Test]
        public void ThenItIsHiddenAtFirst()
        {
            Assert.IsFalse(m_LaidOut.ShowsArrow);
        }

        [Test]
        public void ThenItShowsWhileAPageWaitsToBeTurned()
        {
            m_LaidOut.Window.SetNextPageMarkerShown(true);

            Assert.IsTrue(m_LaidOut.ShowsArrow);
        }

        [Test]
        public void ThenItIsHiddenAgainOnceThePageIsTurned()
        {
            m_LaidOut.Window.SetNextPageMarkerShown(true);
            m_LaidOut.Window.SetNextPageMarkerShown(false);

            Assert.IsFalse(m_LaidOut.ShowsArrow);
        }
    }
}
