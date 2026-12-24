using RPGFramework.Core.Dialogue;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>
    /// A game in English with a character, Knight, called what the test says; a party of three, Knight leading it and its
    /// last place empty; one word, Items/Potion; one number, Money; and one command of its own, Weather, that says how it
    /// was asked.
    /// </summary>
    internal sealed class FakeDialogueWords : IDialogueWords
    {
        private static readonly string[] m_Members = { "Knight", "Mage", string.Empty };

        private int m_Asked;

        internal FakeDialogueWords()
        {
            Language  = "en-GB";
            Knight    = "Arthur";
            Potion    = "Potion";
            Money     = 1500;
            GamesName = "Weather";
            m_Asked   = 0;
        }

        internal string Language { get; set; }

        /// <summary>What the player reads for Knight.</summary>
        internal string Knight { get; set; }

        internal string Potion { get; set; }

        internal long Money { get; set; }

        /// <summary>The name of the game's own command.</summary>
        internal string GamesName { get; set; }

        /// <summary>How many words have been asked for.</summary>
        internal int Asked => m_Asked;

        string IDialogueWords.Language => Language;

        bool IDialogueWords.TryGetCharacter(string character, out string name)
        {
            m_Asked++;
            name = character == "Knight" ? Knight : null;

            return name != null;
        }

        bool IDialogueWords.TryGetMember(int slot, out string name)
        {
            m_Asked++;
            name = slot < 0 || slot >= m_Members.Length ? null : slot == 0 ? Knight : m_Members[slot];

            return name != null;
        }

        bool IDialogueWords.TryGetText(string key, out string text)
        {
            m_Asked++;
            text = key == "Items/Potion" ? Potion : null;

            return text != null;
        }

        bool IDialogueWords.TryGetNumber(string variable, out long number)
        {
            m_Asked++;
            number = variable == "Money" ? Money : 0;

            return variable == "Money";
        }

        bool IDialogueWords.TryGetCommand(string command, string argument, out string text)
        {
            m_Asked++;
            text = command == GamesName ? argument.Length == 0 ? "fine" : "fine " + argument : null;

            return text != null;
        }
    }
}
