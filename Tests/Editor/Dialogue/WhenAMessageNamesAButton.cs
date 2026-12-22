using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Dialogue;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>Confirm is on a button called Cross.</summary>
    internal sealed class WhenAMessageNamesAButton
    {
        [Test]
        public void ThenItShowsWhatTheButtonIsCalled()
        {
            DialogueText text = Markup.Parse("Press {Button Confirm} to go on.", out List<string> problems);

            Assert.AreEqual("Press Cross to go on.", text.Text);
            CollectionAssert.IsEmpty(problems);
        }

        [Test]
        public void ThenAStyleRoundItCoversTheWholeName()
        {
            DialogueText text = Markup.Parse("Press {Location}{Button Confirm}{/Location}.", out List<string> _);

            Assert.IsTrue(text.TryGetColour("Press Cros".Length, out _), "the name's last letter was not styled");
            Assert.IsFalse(text.TryGetColour("Press Cross".Length, out _), "the full stop was styled");
        }

        [Test]
        public void ThenOneThatNamesNoActionIsAProblem()
        {
            string[] problems = Markup.Validate("Press {Button Confrim} to go on.");

            Assert.AreEqual(1, problems.Length, string.Join("; ", problems));
            StringAssert.Contains("Confrim", problems[0]);
        }
    }
}
