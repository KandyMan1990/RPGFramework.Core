using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Dialogue;

namespace RPGFramework.Core.Tests.Dialogue
{
    internal sealed class WhenAMessageVariableIsShown
    {
        [Test]
        public void ThenItShowsTheVariablesValue()
        {
            DialogueText text = Markup.Parse("You have {Var 0} gold and {Var 7} potions.", out List<string> _, new[] { 1500, 0, 0, 0, 0, 0, 0, 3 });

            Assert.AreEqual("You have 1,500 gold and 3 potions.", text.Text);
        }

        [TestCase("en-GB", "1,234,567")]
        [TestCase("de-DE", "1.234.567")]
        public void ThenItsThousandsAreGroupedAsTheLanguageGroupsThem(string language, string shown)
        {
            FakeDialogueWords words = new FakeDialogueWords { Language = language };

            Assert.AreEqual(shown, Markup.Parse("{Var 0}", words, out List<string> _, 1234567).Text);
        }

        [TestCase("{Var 0 plain}", "1234")]
        [TestCase("{Var 0 hex}",   "4D2")]
        public void ThenItCanBeShownAnotherWay(string line, string shown)
        {
            DialogueText text = Markup.Parse(line, out List<string> problems, new[] { 1234 });

            Assert.AreEqual(shown, text.Text);
            CollectionAssert.IsEmpty(problems);
        }

        [Test]
        public void ThenAWayItCannotBeShownIsAProblem()
        {
            Assert.AreEqual(1, Markup.Validate("{Var 0 roman}").Length);
        }

        [Test]
        public void ThenOneWithNoValueShowsZero()
        {
            DialogueText text = Markup.Parse("{Var 2}", out List<string> problems);

            Assert.AreEqual("0", text.Text);
            CollectionAssert.IsEmpty(problems);
        }

        [Test]
        public void ThenASlotPastTheLastIsAProblem()
        {
            Markup.Parse("{Var 8}", out List<string> problems);

            Assert.AreEqual(1, problems.Count, string.Join("; ", problems));
        }
    }
}
