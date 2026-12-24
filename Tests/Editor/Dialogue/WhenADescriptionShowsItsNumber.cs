using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Dialogue;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>A description of something whose effect is given 1500 and 8.</summary>
    internal sealed class WhenADescriptionShowsItsNumber
    {
        [TestCase("Restores {Amount} HP.",                 "Restores 1,500 HP.")]
        [TestCase("Restores {Amount plain} HP.",           "Restores 1500 HP.")]
        [TestCase("Restores {Amount hex} HP.",             "Restores 5DC HP.")]
        [TestCase("Restores {Amount}/{Amount 2} of it.",   "Restores 1,500/8 of it.")]
        [TestCase("Restores {Amount 2 plain} of it.",      "Restores 8 of it.")]
        public void ThenItIsTheEffectsOwn(string source, string shown)
        {
            DialogueText text = Read(source, "en-GB", out List<string> problems);

            Assert.AreEqual(shown, text.Text);
            CollectionAssert.IsEmpty(problems);
        }

        [Test]
        public void ThenItsThousandsAreGroupedAsTheLanguageGroupsThem()
        {
            Assert.AreEqual("1.500", Read("{Amount}", "de-DE", out List<string> _).Text);
        }

        [TestCase("{Amount roman}")]
        [TestCase("{Amount 3}")]
        public void ThenAWayItCannotBeShownIsAProblem(string source)
        {
            Read(source, "en-GB", out List<string> problems);

            Assert.AreEqual(1, problems.Count, string.Join("; ", problems));
        }

        private static DialogueText Read(string source, string language, out List<string> problems)
        {
            return Markup.ParseMenuText(source, new FakeDialogueWords { Language = language }, new long?[] { 1500, 8 }, out problems);
        }
    }
}
