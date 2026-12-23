using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Dialogue;

namespace RPGFramework.Core.Tests.Dialogue
{
    internal sealed class WhenAMessageNamesAPartyMember
    {
        [TestCase("{Member 0}", "Arthur")]
        [TestCase("{Member 1}", "Mage")]
        public void ThenItShowsWhoeverIsInThatPlace(string line, string shown)
        {
            Assert.AreEqual(shown, Markup.Parse(line, out List<string> _).Text);
        }

        [Test]
        public void ThenAnEmptyPlaceShowsNothing()
        {
            DialogueText text = Markup.Parse("[{Member 2}]", out List<string> problems);

            Assert.AreEqual("[]", text.Text);
            CollectionAssert.IsEmpty(problems);
        }

        [TestCase("{Member 3}")]
        [TestCase("{Member -1}")]
        [TestCase("{Member Knight}")]
        [TestCase("{Member}")]
        public void ThenAPlaceThePartyDoesNotHaveIsAProblem(string line)
        {
            Assert.AreEqual(1, Markup.Validate(line).Length);
        }
    }
}
