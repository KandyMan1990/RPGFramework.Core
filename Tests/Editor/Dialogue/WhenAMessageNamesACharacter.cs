using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Dialogue;

namespace RPGFramework.Core.Tests.Dialogue
{
    internal sealed class WhenAMessageNamesACharacter
    {
        [Test]
        public void ThenItShowsTheNameThePlayerReads()
        {
            DialogueText text = Markup.Parse("I am {Character Knight}.", out List<string> problems);

            Assert.AreEqual("I am Arthur.", text.Text);
            CollectionAssert.IsEmpty(problems);
        }

        [Test]
        public void ThenAStyleRoundItCoversTheWholeName()
        {
            DialogueText text = Markup.Parse("{Location}{Character Knight}{/Location}!", out List<string> _);

            Assert.IsTrue(text.TryGetColour("Arthu".Length, out _), "the name's last letter was not styled");
            Assert.IsFalse(text.TryGetColour("Arthur".Length, out _), "what follows it was styled");
        }

        [TestCase("{Character Knigth}")]
        [TestCase("{Character}")]
        public void ThenOneTheGameDoesNotHaveIsAProblem(string line)
        {
            Assert.AreEqual(1, Markup.Validate(line).Length);
        }
    }
}
