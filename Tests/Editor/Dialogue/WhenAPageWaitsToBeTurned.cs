using System.Threading;
using NUnit.Framework;
using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Dialogue.Flows;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>A line in a window whose pages are typed at once.</summary>
    internal sealed class WhenAPageWaitsToBeTurned
    {
        private FakeDialogueWindow      m_Window;
        private CancellationTokenSource m_Close;

        [SetUp]
        public void SetUp()
        {
            m_Window = Presses.NewWindow();
            m_Close  = new CancellationTokenSource();
        }

        [TearDown]
        public void TearDown()
        {
            m_Close.Cancel();
            m_Close.Dispose();
        }

        [TestCase("One.{NewPage}Two.",          true)]
        [TestCase("One.{NewPage Unmarked}Two.", false)]
        [TestCase("One.",                       false)]
        public void ThenItsWindowSaysWhetherThereIsMore(string line, bool isMarked)
        {
            Show(new TextDialogueFlow(), line);

            Assert.AreEqual(isMarked, m_Window.IsMarked);
        }

        [Test]
        public void ThenABackgroundWindowSaysSoToo()
        {
            Show(new UnansweredDialogueFlow(), "One.{NewPage}Two.");

            Assert.IsTrue(m_Window.IsMarked);
        }

        [Test]
        public void ThenOneStillTypingDoesNot()
        {
            m_Window.HoldTyping();

            Show(new TextDialogueFlow(), "One.{NewPage}Two.");

            Assert.IsFalse(m_Window.IsMarked);

            m_Window.FinishTyping();
        }

        private void Show(IDialogueFlow flow, string line)
        {
            _ = flow.RunAsync(m_Window, new[] { line }, Presses.ContextWith(m_Window, flow.Kind), m_Close.Token);
        }
    }
}
