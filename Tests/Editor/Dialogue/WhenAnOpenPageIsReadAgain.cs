using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Dialogue;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>A page read once, everything it names then changed, and read again as when the player picks up another device.</summary>
    internal sealed class WhenAnOpenPageIsReadAgain
    {
        private const string LINE = "{Character Knight} {Member 0} {Text Items/Potion} {Weather today} {Var 0} {Var Money} {Character Nobody}";

        private FakeDialogueWords m_Words;
        private IDialogueWords    m_Kept;
        private string            m_Opened;
        private int               m_Asked;

        [SetUp]
        public void SetUp()
        {
            m_Words  = new FakeDialogueWords();
            m_Kept   = new KeptDialogueWords(m_Words);
            m_Opened = Markup.Parse(LINE, m_Kept, out List<string> _, 1000).Text;
            m_Asked  = m_Words.Asked;

            m_Words.Knight    = "Lancelot";
            m_Words.Potion    = "Elixir";
            m_Words.Money     = 20;
            m_Words.GamesName = "Other";
            m_Words.Language  = "de-DE";
        }

        [Test]
        public void ThenItsWordsAreThoseItOpenedWith()
        {
            Assert.AreEqual(m_Opened, Markup.Parse(LINE, m_Kept, out List<string> _, 1000).Text);
        }

        [Test]
        public void ThenNothingIsAskedForAgain()
        {
            Markup.Parse(LINE, m_Kept, out List<string> _, 1000);

            Assert.AreEqual(m_Asked, m_Words.Asked);
        }
    }
}
