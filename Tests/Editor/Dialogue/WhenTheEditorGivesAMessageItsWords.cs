using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Editor.Dialogue;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>
    /// A project of two named characters, a party of three, Money in its variable map, and a Weather command that is raining
    /// for a sample.
    /// </summary>
    internal sealed class WhenTheEditorGivesAMessageItsWords
    {
        private Characters m_Characters;

        [SetUp]
        public void SetUp()
        {
            m_Characters = new Characters();
        }

        [TearDown]
        public void TearDown()
        {
            m_Characters.Destroy();
        }

        [TestCase("{Character Knight}",  Characters.KNIGHTS_KEY + " in de-DE")]
        [TestCase("{Member 0}",          Characters.KNIGHTS_KEY + " in de-DE")]
        [TestCase("{Member 2}",          "")]
        [TestCase("{Text Items/Potion}", "Items/Potion in de-DE")]
        [TestCase("{Weather}",           "raining")]
        [TestCase("{Var Money}",         "0")]
        public void ThenThePreviewShowsTheTextLastGenerated(string line, string shown)
        {
            ProjectDialogueWords words = Words(new FakeGeneratedText());
            words.Language = "de-DE";

            DialogueText text = Markup.Parse(line, words, out List<string> problems);

            Assert.AreEqual(shown, text.Text);
            CollectionAssert.IsEmpty(problems);
        }

        [Test]
        public void ThenThePreviewFindsAKeyNoSheetHas()
        {
            Assert.AreEqual(1, Markup.Validate("{Text Items/Poison}", Words(new FakeGeneratedText())).Length);
        }

        [Test]
        public void ThenAKeyArrivingWithItsLineIsLeftToExport()
        {
            CollectionAssert.IsEmpty(Markup.Validate("{Text Items/Poison}", Words(null)));
        }

        [TestCase("{Character Shadow}")]
        [TestCase("{Character Nobody}")]
        [TestCase("{Member 3}")]
        [TestCase("{Wether}")]
        [TestCase("{Var Moeny}")]
        public void ThenWhatTheProjectDoesNotHaveIsAProblem(string line)
        {
            Assert.AreEqual(1, Markup.Validate(line, Words(null)).Length);
        }

        [TestCase("Hello.")]
        [TestCase("{Var 0}{Weather}")]
        [TestCase("{Text Items/Potion}{NewPage}{Text Items/Potion}", "Items/Potion")]
        [TestCase("[{Character Knight}]Hello.",                     Characters.KNIGHTS_KEY)]
        [TestCase("{Member 2}",                                     Characters.KNIGHTS_KEY, Characters.MAGES_KEY)]
        public void ThenALinesKeysAreThoseItsCommandsShow(string line, params string[] keys)
        {
            ProjectDialogueWords words = Words(null);

            Markup.Validate(line, words);

            CollectionAssert.AreEquivalent(keys, words.KeysShown);
        }

        private ProjectDialogueWords Words(FakeGeneratedText files)
        {
            IVariableMap map = new TestVariableMap().Add(CoreVariables.MONEY, MemoryBank.Persistent, VariableWidth.UInt, 0, 0);

            return new ProjectDialogueWords(m_Characters.Named, 3, new[] { new DialogueCommandAttribute("Weather", "raining") }, map, files);
        }
    }
}
