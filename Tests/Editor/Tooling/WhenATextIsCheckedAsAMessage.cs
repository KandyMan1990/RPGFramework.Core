using NUnit.Framework;
using RPGFramework.Core.Editor.Dialogue;

namespace RPGFramework.Core.Tests.Tooling
{
    /// <summary>A text shown in a message window rather than in a menu, by its key, as a tutorial's words are.</summary>
    internal sealed class WhenATextIsCheckedAsAMessage
    {
        private const string KEY = "Lessons/Welcome";

        private WrittenTexts m_Texts;

        [SetUp]
        public void SetUp()
        {
            m_Texts = new WrittenTexts();
        }

        [Test]
        public void ThenACommandOnlyAMessageHasIsNoProblem()
        {
            m_Texts.Add(KEY, "This is {Speed 0.5}slow{/Speed}.");

            Assert.That(Checked().MessageProblems(KEY), Is.Empty);
        }

        [Test]
        public void ThenTheSameTextInAMenuHasOne()
        {
            m_Texts.Add(KEY, "This is {Speed 0.5}slow{/Speed}.");

            Assert.That(Checked().Problems(KEY), Is.Not.Empty);
        }

        [Test]
        public void ThenAWrongCommandIsAProblemInItsLanguage()
        {
            m_Texts.Add(KEY, "{Button Confirm} goes on.", "{Button Confirmer} pour continuer.");

            string[] problems = Checked().MessageProblems(KEY);

            Assert.That(problems, Has.Length.EqualTo(1));
            Assert.That(problems[0], Does.StartWith(WrittenTexts.FRENCH + ": "));
        }

        [Test]
        public void ThenAWordNoSheetHoldsIsAProblem()
        {
            m_Texts.Add(KEY, "{Text Items/Potion}");

            Assert.That(Checked().MessageProblems(KEY)[0], Does.Contain("[Items/Potion], which no sheet holds"));
        }

        [Test]
        public void ThenAKeyWrittenIsHeld()
        {
            m_Texts.Add(KEY, "Look here.");

            Assert.IsTrue(Checked().Holds(KEY));
        }

        [Test]
        public void ThenAKeyNotWrittenIsNot()
        {
            Assert.IsFalse(Checked().Holds(KEY));
        }

        private IMenuTextValidator Checked() => m_Texts.Texts;
    }
}
