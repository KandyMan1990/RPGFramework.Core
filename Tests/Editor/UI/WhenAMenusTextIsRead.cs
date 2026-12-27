using NUnit.Framework;
using RPGFramework.Core.Tests.Dialogue;
using RPGFramework.Core.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.UI
{
    /// <summary>A menu's layout holding a marked-up label inside another element, its text there before it is read.</summary>
    internal sealed class WhenAMenusTextIsRead
    {
        private FakeDialogueWords m_Words;
        private MarkupLabel       m_Label;

        [SetUp]
        public void SetUp()
        {
            VisualElement menu = new VisualElement();
            VisualElement row  = new VisualElement();

            m_Words = new FakeDialogueWords();
            m_Label = new MarkupLabel { markup = "{Button Confirm} to go on" };

            row.Add(m_Label);
            menu.Add(row);

            new MarkedUpLabels(m_Words).Service.Attach(menu);
        }

        [Test]
        public void ThenItsButtonIsThePlayersControl()
        {
            Assert.AreEqual("Cross to go on", m_Label.text);
        }

        [Test]
        public void ThenItKeepsWhatWasWritten()
        {
            Assert.AreEqual("{Button Confirm} to go on", m_Label.markup);
        }

        [Test]
        public void ThenTextGivenLaterIsReadToo()
        {
            m_Label.markup = "A {Text Items/Potion}, {Var Money} each";

            Assert.AreEqual("A Potion, 1,500 each", m_Label.text);
        }

        [Test]
        public void ThenTheSameTextGivenAgainIsReadAfresh()
        {
            m_Label.markup = "{Var Money}";
            m_Words.Money  = 20;
            m_Label.markup = "{Var Money}";

            Assert.AreEqual("20", m_Label.text);
        }

        [Test]
        public void ThenADescriptionShowsItsNumbers()
        {
            m_Label.ShowDescription("Restores {Amount} HP, {Amount 2} times", 50, 3);

            Assert.AreEqual("Restores 50 HP, 3 times", m_Label.text);
        }

        [Test]
        public void ThenANoticeShowsWhoAndHowMuch()
        {
            m_Label.ShowNotice("{Name} recovers {Amount} HP", "Mage", 20, 0);

            Assert.AreEqual("Mage recovers 20 HP", m_Label.text);
        }

        [Test]
        public void ThenTextAfterANoticeHasNoOneToName()
        {
            m_Label.ShowNotice("{Name} recovers {Amount} HP", "Mage", 20, 0);
            m_Label.markup = "{Name}.";

            Assert.AreEqual(".", m_Label.text);
        }

        [Test]
        public void ThenSquareBracketsAreOrdinaryText()
        {
            m_Label.markup = "[Knight] rests";

            Assert.AreEqual("[Knight] rests", m_Label.text);
        }

        [Test]
        public void ThenATagIsOrdinaryText()
        {
            m_Label.markup = "<b>bold</b>";

            Assert.AreEqual("<b>bold</b>", m_Label.text);
            Assert.IsFalse(m_Label.enableRichText);
        }

        [Test]
        public void ThenNoTextIsNothing()
        {
            m_Label.markup = null;

            Assert.AreEqual(string.Empty, m_Label.text);
        }

        [Test]
        public void ThenALabelNotReadShowsItsTextAsWritten()
        {
            MarkupLabel label = new MarkupLabel { markup = "{Button Confirm}" };

            Assert.AreEqual("{Button Confirm}", label.text);
        }
    }
}
