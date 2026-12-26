using NUnit.Framework;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>Core's own window layout, which a game uses until it draws one of its own.</summary>
    internal sealed class WhenAWindowsLayoutHasNoArrow
    {
        private const string LAYOUT = "Packages/com.rpgframework.core/Runtime/Dialogue/UXML/DialogueWindowUI.uxml";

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
        public void ThenAPageThatWaitsToBeTurnedShowsNone()
        {
            m_LaidOut.Window.SetNextPageMarkerShown(true);

            Assert.IsNull(m_LaidOut.Arrow);
        }
    }
}
