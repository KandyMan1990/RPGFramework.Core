using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Dialogue;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>A game whose classes declare one command, Weather.</summary>
    internal sealed class WhenTheGamesDialogueCommandsAreChecked
    {
        [Test]
        public void ThenOneDeclaredAndAddedIsFine()
        {
            CollectionAssert.IsEmpty(ProblemsWith("Weather"));
        }

        [Test]
        public void ThenOneNeverAddedIsAProblem()
        {
            Assert.AreEqual(1, ProblemsWith().Count);
        }

        [TestCase("Rank")]
        [TestCase("Blink")]
        public void ThenOneNotDeclaredOrTheFrameworksIsAProblem(string name)
        {
            Assert.AreEqual(1, ProblemsWith("Weather", name).Count);
        }

        private static List<string> ProblemsWith(params string[] added)
        {
            List<string> problems = new List<string>();

            DialogueCommandDatabaseCheck.Check(new FakeDialogueCommands(added), new[] { new DialogueCommandAttribute("Weather", "raining") }, problems);

            return problems;
        }
    }
}
