using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Dialogue;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>Weather, which says how it was asked.</summary>
    internal sealed class WhenAMessageUsesTheGamesOwnCommand
    {
        [TestCase("It is {Weather}.",          "It is fine.")]
        [TestCase("It is {Weather tomorrow}.", "It is fine tomorrow.")]
        public void ThenItShowsWhatTheGameGives(string line, string shown)
        {
            DialogueText text = Markup.Parse(line, out List<string> problems);

            Assert.AreEqual(shown, text.Text);
            CollectionAssert.IsEmpty(problems);
        }

        [TestCase("Blink",    "{Blink}x{/Blink}")]
        [TestCase("Location", "{Location}x{/Location}")]
        public void ThenOneNamedAsSomethingElseIsAProblem(string name, string line)
        {
            string[] problems = Markup.Validate(line, new FakeDialogueWords { GamesName = name });

            Assert.AreEqual(1, problems.Length, string.Join("; ", problems));
        }
    }
}
