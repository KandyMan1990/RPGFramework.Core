using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Dialogue;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>A player who typed what a writer would for a command, for a speaker, for a page and for Unity's own tag.</summary>
    internal sealed class WhenAChosenNameHoldsMarkup
    {
        [TestCase("{Blink}")]
        [TestCase("{")]
        [TestCase("]")]
        [TestCase("{NewPage}")]
        public void ThenItIsOnlyLetters(string name)
        {
            DialogueText text = Markup.ParsePage("[{Character Knight}]I am {Character Knight}.", new FakeDialogueWords { Knight = name }, out List<string> problems);

            Assert.AreEqual($"{name}\nI am {name}.", text.Text);
            CollectionAssert.IsEmpty(problems);
        }

        [Test]
        public void ThenATagBesideAnIconIsCutApart()
        {
            DialogueText text = new DialogueText("</noparse>" + DialogueText.ICON, 0, new DialoguePause[0], new DialogueMark[0], new DialogueTextSpan[0], new[] { new DialogueIcon(10, "Star") });

            Assert.AreEqual("<noparse><</noparse><noparse>/noparse></noparse><sprite name=\"Star\"><noparse></noparse>", text.ToLabelText());
        }
    }
}
