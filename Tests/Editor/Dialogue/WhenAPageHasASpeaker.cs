using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Dialogue;
using UnityEngine;

namespace RPGFramework.Core.Tests.Dialogue
{
    internal sealed class WhenAPageHasASpeaker
    {
        [Test]
        public void ThenTheyAreOnALineOfTheirOwn()
        {
            Assert.AreEqual("Guard\nHalt!", Read("[Guard]Halt!").Text);
        }

        [Test]
        public void ThenOnlyWhatTheySayIsTyped()
        {
            Assert.AreEqual("Guard\n".Length, Read("[Guard]Halt!").TypedFrom);
        }

        [Test]
        public void ThenTheirNameCanBeACharactersInAColour()
        {
            DialogueText text = Read("[{Location}{Character Knight}{/Location}]Halt!");

            Assert.AreEqual("Arthur\nHalt!", text.Text);
            Assert.IsTrue(text.TryGetColour(0, out Color colour), "the name was not coloured");
            Assert.IsTrue(Markup.Same(Color.yellow, colour), colour.ToString());
            Assert.IsFalse(text.TryGetColour("Arthur\n".Length, out _), "what they say was coloured");
        }

        [Test]
        public void ThenOneWhoIsNobodyHasNoLine()
        {
            DialogueText text = Read("[{Location}{Member 2}{/Location}]Halt!");

            Assert.AreEqual("Halt!", text.Text);
            Assert.AreEqual(0, text.TypedFrom);
            Assert.IsFalse(text.TryGetColour(0, out _), "what they say was coloured");
        }

        [TestCase("[Guard{Wait 1}]Halt!")]
        [TestCase("[{Speed 2}Guard{/Speed}]Halt!")]
        [TestCase("[{Instant}Guard{/Instant}]Halt!")]
        [TestCase("[Guard{NewPage}]Halt!")]
        [TestCase("[{Location}Guard]Halt!")]
        public void ThenWhatCannotBeInTheirBracketsIsAProblem(string line)
        {
            string[] problems = Markup.Validate(line);

            Assert.AreEqual(1, problems.Length, string.Join("; ", problems));
        }

        private static DialogueText Read(string line)
        {
            DialogueText text = Markup.ParsePage(line, new FakeDialogueWords(), out List<string> problems);

            CollectionAssert.IsEmpty(problems);

            return text;
        }
    }
}
