using System.Collections.Generic;

namespace RPGFramework.Core.Dialogue
{
    /// <summary>
    /// The words and numbers a page, or a menu's text, opened with, each asked for once. An open page is read again as its
    /// buttons change, which can be under the menu, with the sheets its names are in unloaded.
    /// </summary>
    internal sealed class KeptDialogueWords : IDialogueWords
    {
        private readonly IDialogueWords             m_Words;
        private readonly string                     m_Language;
        private readonly Dictionary<string, string> m_Characters;
        private readonly Dictionary<int, string>    m_Members;
        private readonly Dictionary<string, string> m_Texts;
        private readonly Dictionary<string, long?>  m_Numbers;
        private readonly Dictionary<string, string> m_Commands;

        internal KeptDialogueWords(IDialogueWords words)
        {
            m_Words      = words;
            m_Language   = words.Language;
            m_Characters = new Dictionary<string, string>();
            m_Members    = new Dictionary<int, string>();
            m_Texts      = new Dictionary<string, string>();
            m_Numbers    = new Dictionary<string, long?>();
            m_Commands   = new Dictionary<string, string>();
        }

        string IDialogueWords.Language => m_Language;

        bool IDialogueWords.TryGetCharacter(string character, out string name)
        {
            if (!m_Characters.TryGetValue(character, out name))
            {
                m_Words.TryGetCharacter(character, out name);
                m_Characters.Add(character, name);
            }

            return name != null;
        }

        bool IDialogueWords.TryGetMember(int slot, out string name)
        {
            if (!m_Members.TryGetValue(slot, out name))
            {
                m_Words.TryGetMember(slot, out name);
                m_Members.Add(slot, name);
            }

            return name != null;
        }

        bool IDialogueWords.TryGetText(string key, out string text)
        {
            if (!m_Texts.TryGetValue(key, out text))
            {
                m_Words.TryGetText(key, out text);
                m_Texts.Add(key, text);
            }

            return text != null;
        }

        bool IDialogueWords.TryGetNumber(string variable, out long number)
        {
            if (!m_Numbers.TryGetValue(variable, out long? kept))
            {
                kept = m_Words.TryGetNumber(variable, out long found) ? found : (long?)null;
                m_Numbers.Add(variable, kept);
            }

            number = kept ?? 0;

            return kept.HasValue;
        }

        bool IDialogueWords.TryGetCommand(string command, string argument, out string text)
        {
            string written = $"{command} {argument}";

            if (!m_Commands.TryGetValue(written, out text))
            {
                m_Words.TryGetCommand(command, argument, out text);
                m_Commands.Add(written, text);
            }

            return text != null;
        }
    }
}
