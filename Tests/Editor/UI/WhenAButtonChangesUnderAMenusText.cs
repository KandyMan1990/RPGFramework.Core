using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Tests.Dialogue;
using RPGFramework.Core.UI;
using UnityEditor;
using UnityEngine.TestTools;

namespace RPGFramework.Core.Tests.UI
{
    /// <summary>A help line on a panel, naming confirm and the party's money, the money spent and then confirm put on E.</summary>
    internal sealed class WhenAButtonChangesUnderAMenusText
    {
        private const int MOST_FRAMES = 300;

        private EditorWindow   m_Window;
        private MarkedUpLabels m_Labels;
        private MarkupLabel    m_Label;

        [SetUp]
        public void SetUp()
        {
            FakeDialogueWords words = new FakeDialogueWords();

            m_Window = EditorWindow.GetWindow<ScopePanel.PanelWindow>();
            m_Labels = new MarkedUpLabels(words);
            m_Label  = new MarkupLabel { markup = "{Button Confirm}: {Var Money}" };

            m_Window.rootVisualElement.Add(m_Label);
            m_Labels.Service.Attach(m_Window.rootVisualElement);

            words.Money = 20;
        }

        [TearDown]
        public void TearDown()
        {
            m_Window.Close();
        }

        [UnityTest]
        public IEnumerator ThenItShowsTheNewControlAndTheNumberItHad()
        {
            m_Labels.Confirm("E");

            yield return Wait();

            Assert.AreEqual("E: 1,500", m_Label.text);
        }

        [Test]
        public void ThenALabelTakenAwayHearsNoMore()
        {
            m_Label.RemoveFromHierarchy();

            Assert.IsFalse(m_Labels.IsHeard);
        }

        [Test]
        public void ThenOnePutBackShowsWhatItMissed()
        {
            m_Label.RemoveFromHierarchy();
            m_Labels.Confirm("E");
            m_Window.rootVisualElement.Add(m_Label);

            Assert.AreEqual("E: 1,500", m_Label.text);
            Assert.IsTrue(m_Labels.IsHeard);
        }

        [Test]
        public void ThenOneReadTwiceHearsOnce()
        {
            m_Labels.Service.Attach(m_Window.rootVisualElement);
            m_Label.RemoveFromHierarchy();

            Assert.IsFalse(m_Labels.IsHeard);
        }

        private IEnumerator Wait()
        {
            string before = m_Label.text;

            for (int i = 0; i < MOST_FRAMES && m_Label.text == before; i++)
            {
                m_Window.Repaint();

                yield return null;
            }
        }
    }
}
