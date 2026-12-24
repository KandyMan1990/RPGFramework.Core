using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Dialogue;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>Words counted by the two numbers an effect is given, 1 and 8, and by the party's money.</summary>
    internal sealed class WhenAWordFollowsAnItemsNumber
    {
        [TestCase("{Plural Amount point|points}",     "point")]
        [TestCase("{Plural Amount 2 point|points}",   "points")]
        [TestCase("{Plural Money coin|coins}",        "coins")]
        public void ThenItTakesTheNumbersForm(string source, string shown)
        {
            DialogueText text = Markup.ParseMenuText(source, new FakeDialogueWords(), new long?[] { 1, 8 }, out List<string> problems);

            Assert.AreEqual(shown, text.Text);
            CollectionAssert.IsEmpty(problems);
        }

        [TestCase("{Plural Amount}")]
        [TestCase("{Plural Amount 2}")]
        [TestCase("{Plural Moeny coin|coins}")]
        public void ThenANumberOrFormsLeftOutAreAProblem(string source)
        {
            Markup.ParseMenuText(source, new FakeDialogueWords(), new long?[] { 1, 8 }, out List<string> problems);

            Assert.AreEqual(1, problems.Count, string.Join("; ", problems));
        }

        [Test]
        public void ThenAMessageHasNoSuchNumber()
        {
            Assert.AreEqual(1, Markup.Validate("{Plural Amount point|points}").Length);
        }
    }
}
