using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Dialogue.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>Lines typed at five characters a second, ticked by hand.</summary>
    internal sealed class WhenARunHasASpeedOfItsOwn
    {
        private const float CHARACTERS_PER_SECOND = 5f;
        private const float STEP                  = 0.05f;

        private DialogueTextView m_View;

        [SetUp]
        public void SetUp()
        {
            m_View = new DialogueTextView(new Label());
        }

        [TestCase("{Speed 0.5}Hello{/Speed}",           2f)]
        [TestCase("{Speed 2}Hello{/Speed}",             0.5f)]
        [TestCase("Hello{Speed 2}Hello{/Speed}",        1.5f)]
        [TestCase("{Instant}Hello {/Instant}World",     1f)]
        [TestCase("{Speed 0.5}{Speed 2}Hello{/Speed}{/Speed}", 0.5f)]
        [TestCase("{Instant}Hello{Wait 1}Hello{/Instant}", 1f)]
        public void ThenItIsTypedAtIt(string line, float seconds)
        {
            Show(line);

            Tick(seconds - 0.2f);
            Assert.IsTrue(m_View.IsTyping, "it was typed too soon");

            Tick(0.4f);
            Assert.IsFalse(m_View.IsTyping, "it was still typing");
        }

        [TestCase("{Speed 0}a{/Speed}")]
        [TestCase("{Speed -1}a{/Speed}")]
        [TestCase("{Speed fast}a{/Speed}")]
        [TestCase("{Speed}a{/Speed}")]
        [TestCase("{Instant}a")]
        public void ThenOneThatIsNoSpeedIsAProblem(string line)
        {
            Assert.AreEqual(1, Markup.Validate(line).Length);
        }

        private void Show(string line)
        {
            DialogueText text = Markup.Parse(line, out List<string> problems);

            CollectionAssert.IsEmpty(problems);

            m_View.Show(text);
        }

        private void Tick(float seconds)
        {
            for (float ticked = 0f; ticked < seconds - STEP / 2f; ticked += STEP)
            {
                m_View.Tick(STEP, CHARACTERS_PER_SECOND);
            }
        }
    }
}
