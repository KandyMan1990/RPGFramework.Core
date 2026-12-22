using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Dialogue;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>Confirm is on a button called Cross, which the game has an icon for.</summary>
    internal sealed class WhenAMessageShowsAButtonsIcon
    {
        private const string LINE = "Press {Location}{Button Confirm}{/Location}{Wait 1} to go on.";

        private DialogueText m_Text;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Text = Markup.ParseWithIcon(LINE, "Gamepad/buttonSouth", out m_Problems);
        }

        [Test]
        public void ThenItTakesOneCharacter()
        {
            Assert.AreEqual("Press ".Length + 1 + " to go on.".Length, m_Text.Text.Length);
        }

        [Test]
        public void ThenItsNameIsNotShown()
        {
            StringAssert.DoesNotContain("Cross", m_Text.ToLabelText(string.Empty));
        }

        [Test]
        public void ThenAStyleRoundItCoversItAlone()
        {
            Assert.IsTrue(m_Text.TryGetColour("Press ".Length, out _), "the icon was not styled");
            Assert.IsFalse(m_Text.TryGetColour("Press ".Length + 1, out _), "the space after it was styled");
        }

        [Test]
        public void ThenAWaitAfterItHoldsOnceItIsShown()
        {
            Assert.AreEqual("Press ".Length + 1, m_Text.Pauses[0].Index);
        }

        [Test]
        public void ThenItIsNoProblem()
        {
            CollectionAssert.IsEmpty(m_Problems);
        }
    }
}
