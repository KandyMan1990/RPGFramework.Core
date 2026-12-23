using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Dialogue;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>Potions counted by message variable 0, in a language's own forms.</summary>
    internal sealed class WhenAWordFollowsANumber
    {
        [TestCase(0, "potions")]
        [TestCase(1, "potion")]
        [TestCase(2, "potions")]
        public void ThenItTakesTheNumbersForm(int count, string shown)
        {
            DialogueText text = Markup.Parse("{Plural 0 potion|potions}", out List<string> problems, new[] { count });

            Assert.AreEqual(shown, text.Text);
            CollectionAssert.IsEmpty(problems);
        }

        [Test]
        public void ThenAFormCanBeSeveralWords()
        {
            Assert.AreEqual("small potions", Markup.Parse("{Plural 0 small potion | small potions}", out List<string> _, new[] { 5 }).Text);
        }

        [TestCase("fr-FR", 0, "a")]
        [TestCase("pl-PL", 3, "b")]
        [TestCase("ja-JP", 3, "a")]
        public void ThenTheLanguagesOwnRuleChooses(string language, int count, string shown)
        {
            FakeDialogueWords words = new FakeDialogueWords { Language = language };

            Assert.AreEqual(shown, Markup.Parse("{Plural 0 a|b|c}", words, out List<string> _, count).Text);
        }

        [TestCase("en-GB", "{Plural 0 potion}")]
        [TestCase("en-GB", "{Plural 0 a|b|c}")]
        [TestCase("pl-PL", "{Plural 0 a|b}")]
        [TestCase("en-GB", "{Plural 9 a|b}")]
        [TestCase("en-GB", "{Plural 0}")]
        [TestCase("en-GB", "{Plural a|b}")]
        public void ThenFormsTheLanguageDoesNotHaveAreAProblem(string language, string line)
        {
            Assert.AreEqual(1, Markup.Validate(line, new FakeDialogueWords { Language = language }).Length);
        }

        [Test]
        public void ThenALanguageWithNoRuleSaysItIsReadAsEnglish()
        {
            string[] problems = Markup.Validate("{Plural 0 a}", new FakeDialogueWords { Language = "tlh" });

            Assert.AreEqual(1, problems.Length);
            StringAssert.Contains("English", problems[0]);
        }

        [Test]
        public void ThenAFormMissingInPlayIsTheLast()
        {
            Assert.AreEqual("a", Markup.Parse("{Plural 0 a}", out List<string> _, new[] { 5 }).Text);
        }
    }
}
