using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Dialogue;
using RPGFramework.Hashing;

namespace RPGFramework.Core.Tests.Dialogue
{
    internal sealed class WhenAMarkIsWritten
    {
        [Test]
        public void ThenItShowsNothing()
        {
            Assert.AreEqual("I said GET OUT!", Markup.Parse("I said {Mark Slam}GET OUT!", out List<string> problems).Text);
            CollectionAssert.IsEmpty(problems);
        }

        [Test]
        public void ThenItIsBeforeTheCharacterAfterIt()
        {
            DialogueText text = Markup.Parse("I said {Mark Slam}GET OUT!", out List<string> _);

            Assert.AreEqual(1, text.Marks.Count);
            Assert.AreEqual(7, text.Marks[0].Index);
            Assert.AreEqual(Fnv1a64.Hash("Slam"), text.Marks[0].Id);
        }

        [TestCase("{Mark}")]
        [TestCase("{Mark }")]
        public void ThenOneWithoutANameIsAProblem(string line)
        {
            Assert.AreEqual(1, Markup.Validate(line).Length);
        }

        [Test]
        public void ThenOneBetweenTheSpeakersBracketsIsAProblem()
        {
            Assert.AreEqual(1, Markup.Validate("[Guard{Mark Slam}] Halt!").Length);
        }

        [TestCase("{Mark Slam}One {Mark Slam}two.")]
        [TestCase("{Mark Slam}One.{NewPage}{Mark Slam}Two.")]
        public void ThenANameUsedTwiceInALineIsAProblem(string line)
        {
            string[] problems = Markup.Validate(line);

            Assert.AreEqual(1, problems.Length, string.Join("; ", problems));
            StringAssert.Contains("{Mark Slam}", problems[0]);
        }

        [Test]
        public void ThenTwoNamesAreTwoMarks()
        {
            CollectionAssert.IsEmpty(Markup.Validate("{Mark Slam}One.{NewPage}{Mark Bell}Two."));
        }

        [TestCase("Hello.")]
        [TestCase("{Mark Slam}One {Mark Bell}two.{NewPage}Three {Mark End}", "Slam", "Bell", "End")]
        public void ThenALinesMarksAreThoseOfEveryPage(string line, params string[] marks)
        {
            CollectionAssert.AreEqual(marks, Markup.MarksIn(line));
        }
    }
}
