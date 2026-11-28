using System.Collections;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Dialogue.Flows;
using UnityEditor;
using UnityEngine.TestTools;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>
    /// The player pressing confirm while a window's page is still typing: a press finishes it up to its next wait only
    /// on a window that waits for the player and says a press may.
    /// </summary>
    internal sealed class WhenAPressComesWhileAPageTypes
    {
        private const double MOST_SECONDS  = 5d;
        private const double WATCH_SECONDS = 0.25d;

        private FakeDialogueWindow      m_Window;
        private CancellationTokenSource m_Close;
        private Task                    m_Shown;

        [SetUp]
        public void SetUp()
        {
            m_Window = Presses.NewWindow();
            m_Close  = new CancellationTokenSource();
            m_Shown  = null;

            m_Window.HoldTyping();
        }

        [TearDown]
        public void TearDown()
        {
            m_Close.Cancel();
            m_Window.FinishTyping();
            m_Close.Dispose();
        }

        [UnityTest]
        public IEnumerator ThenAMessageSkipsToItsNextWait()
        {
            ((IDialogueWindow)m_Window).SetMessageSkip(MessageSkip.OnPress);

            yield return Press(new TextDialogueFlow(), MOST_SECONDS);

            Assert.AreEqual(1, m_Window.SkipsToNextWait);
        }

        [UnityTest]
        public IEnumerator ThenItTypesOnWhereTheWindowSaysNot()
        {
            ((IDialogueWindow)m_Window).SetMessageSkip(MessageSkip.Never);

            yield return Press(new TextDialogueFlow(), WATCH_SECONDS);

            Assert.AreEqual(0, m_Window.SkipsToNextWait);
            Assert.AreEqual(0, m_Window.SkipsToEnd);
            Assert.IsFalse(m_Shown.IsCompleted);
        }

        [UnityTest]
        public IEnumerator ThenABackgroundWindowTypesOn()
        {
            ((IDialogueWindow)m_Window).SetMessageSkip(MessageSkip.OnPress);

            yield return Press(new UnansweredDialogueFlow(), WATCH_SECONDS);

            Assert.AreEqual(0, m_Window.SkipsToNextWait);
            Assert.AreEqual(0, m_Window.SkipsToEnd);
        }

        private IEnumerator Press(IDialogueFlow flow, double seconds)
        {
            DialogueInputContext context = Presses.ContextWith(m_Window, flow.Kind);

            m_Shown = flow.RunAsync(m_Window, new[] { "A line still typing." }, context, m_Close.Token);

            Presses.Press(context);

            // A press reaches the flow by way of a worker thread, which takes real time: the editor can tick thirty times
            // in 5 ms.
            double giveUpAt = EditorApplication.timeSinceStartup + seconds;

            while (m_Window.SkipsToNextWait == 0 && EditorApplication.timeSinceStartup < giveUpAt)
            {
                yield return null;
            }
        }
    }
}
