using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Dialogue;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>A word kept under a key, <c>Items/Potion</c>.</summary>
    internal sealed class WhenAMessageNamesAWord
    {
        [Test]
        public void ThenItShowsTheKeysText()
        {
            DialogueText text = Markup.Parse("A {Text Items/Potion}.", out List<string> problems);

            Assert.AreEqual("A Potion.", text.Text);
            CollectionAssert.IsEmpty(problems);
        }

        [Test]
        public void ThenMarkupInItIsNotRead()
        {
            FakeDialogueWords words = new FakeDialogueWords { Potion = "{Blink}Po{Var 0}tion{/Blink}" };

            Assert.AreEqual("{Blink}Po{Var 0}tion{/Blink}", Markup.Parse("{Text Items/Potion}", words, out List<string> _).Text);
        }

        [TestCase("{Text Items/Poison}")]
        [TestCase("{Text Potion}")]
        [TestCase("{Text}")]
        public void ThenAKeyThatIsNotOneIsAProblem(string line)
        {
            Assert.AreEqual(1, Markup.Validate(line).Length);
        }
    }
}
