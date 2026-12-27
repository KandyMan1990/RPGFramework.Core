using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Dialogue;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>What using something that raised a member's strength by 5 says of it.</summary>
    internal sealed class WhenATextNamesWhoItWasUsedOn
    {
        [Test]
        public void ThenItIsTheirName()
        {
            DialogueText text = Read("{Name}'s strength rose by {Amount}.", "Arthur", out List<string> problems);

            Assert.AreEqual("Arthur's strength rose by 5.", text.Text);
            CollectionAssert.IsEmpty(problems);
        }

        [Test]
        public void ThenANameTheyWereGivenIsNeverReadAsMarkup()
        {
            Assert.AreEqual("{Amount} is stronger", Read("{Name} is stronger", "{Amount}", out List<string> _).Text);
        }

        [Test]
        public void ThenACharacterAskedForByItIsAProblem()
        {
            Read("{Name Knight} is stronger", "Arthur", out List<string> problems);

            Assert.AreEqual(1, problems.Count, string.Join("; ", problems));
            StringAssert.Contains("{Character Knight}", problems[0]);
        }

        private static DialogueText Read(string source, string name, out List<string> problems)
        {
            return Markup.ParseNotice(source, new FakeDialogueWords(), new long?[] { 5, 0 }, name, out problems);
        }
    }
}
