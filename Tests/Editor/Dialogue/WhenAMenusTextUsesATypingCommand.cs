using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Dialogue;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>A menu's text, which is shown whole and is given no message variables.</summary>
    internal sealed class WhenAMenusTextUsesATypingCommand
    {
        [TestCase("Read on.{Wait 1} Go back.",        "Read on. Go back.")]
        [TestCase("{Speed 2}Read on.{/Speed}",        "Read on.")]
        [TestCase("{Instant}Read on.{/Instant}",      "Read on.")]
        [TestCase("Read{Mark Slam} on.",              "Read on.")]
        [TestCase("Read on.{NewPage}",                "Read on.")]
        [TestCase("Read on.{NewPage unmarked}",       "Read on.")]
        [TestCase("Read {Var 0}on.",                  "Read on.")]
        [TestCase("Read {Plural 0 page|pages}on.",    "Read on.")]
        public void ThenItShowsNothingAndIsAProblem(string source, string shown)
        {
            DialogueText text = Read(source, out List<string> problems);

            Assert.AreEqual(shown, text.Text);
            Assert.AreEqual(1, problems.Count, string.Join("; ", problems));
        }

        [Test]
        public void ThenNothingHoldsTheTextUp()
        {
            DialogueText text = Read("Read on.{Wait 1}{Mark Slam}", out List<string> _);

            CollectionAssert.IsEmpty(text.Pauses);
            CollectionAssert.IsEmpty(text.Marks);
        }

        [Test]
        public void ThenWhatIsNotAboutTypingIsRead()
        {
            DialogueText text = Read("{Button Confirm}: {Task}a {Text Items/Potion}{/Task}, {Weather}", out List<string> problems);

            Assert.AreEqual("Cross: a Potion, fine", text.Text);
            Assert.IsTrue(text.Blinks);
            CollectionAssert.IsEmpty(problems);
        }

        private static DialogueText Read(string source, out List<string> problems)
        {
            return Markup.ParseMenuText(source, new FakeDialogueWords(), null, out problems);
        }
    }
}
