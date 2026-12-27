using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Dialogue;

namespace RPGFramework.Core.Tests.Dialogue
{
    internal sealed class WhenATextHasNoNameToGive
    {
        [Test]
        public void ThenADescriptionAskingForOneIsAProblem()
        {
            DialogueText text = Markup.ParseMenuText("Heals {Name}.", new FakeDialogueWords(), new long?[] { 5, 0 }, out List<string> problems);

            Assert.AreEqual("Heals .", text.Text);
            Assert.AreEqual(1, problems.Count, string.Join("; ", problems));
            StringAssert.StartsWith("{Name} has no name here", problems[0]);
        }

        [Test]
        public void ThenAMessageAskingForOneIsAProblem()
        {
            Assert.That(Markup.Validate("{Name} is here."), Has.Length.EqualTo(1));
        }
    }
}
