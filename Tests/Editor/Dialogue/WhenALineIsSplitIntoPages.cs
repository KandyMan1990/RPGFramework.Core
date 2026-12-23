using NUnit.Framework;
using RPGFramework.Core.Dialogue;

namespace RPGFramework.Core.Tests.Dialogue
{
    internal sealed class WhenALineIsSplitIntoPages
    {
        [TestCase("One.{NewPage}Two.",          true)]
        [TestCase("One.{NewPage Unmarked}Two.", false)]
        public void ThenAPageIsMarkedUnlessItsBreakSaysNot(string line, bool isMarked)
        {
            DialoguePage[] pages = DialogueUtils.ParseIntoPages(line).Pages;

            Assert.AreEqual(2, pages.Length);
            Assert.AreEqual("One.", pages[0].Text);
            Assert.AreEqual("Two.", pages[1].Text);
            Assert.AreEqual(isMarked, pages[0].IsMarked);
        }

        [Test]
        public void ThenALiteralBreakIsNotOne()
        {
            DialoguePage[] pages = DialogueUtils.ParseIntoPages("Write {{NewPage}.").Pages;

            Assert.AreEqual(1, pages.Length);
            Assert.AreEqual("Write {{NewPage}.", pages[0].Text);
        }

        [Test]
        public void ThenAnyOtherWordAfterOneIsAProblem()
        {
            Assert.AreEqual(1, Markup.Validate("One.{NewPage Later}Two.").Length);
        }
    }
}
