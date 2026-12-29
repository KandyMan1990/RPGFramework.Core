using System.Collections.Generic;
using RPGFramework.Core.Dialogue;
using RPGFramework.Localisation.Editor;

namespace RPGFramework.Core.Editor.Dialogue
{
    /// <summary><see cref="IMenuTextValidator" /> over the project's sheets, its generated text and what its commands may name.</summary>
    public sealed class MenuTextValidator : ISheetTexts
    {
        private static readonly char[] m_Braces = { '{', '}' };

        private readonly ILocalisationFiles m_Files;

        private DialogueMarkupValidator m_Markup;

        public MenuTextValidator() : this(new LocalisationFiles(), null)
        {
        }

        /// <param name="files">The project's keys and the text last generated.</param>
        /// <param name="markup">What a text's commands may name; null to find the project's once a text has one.</param>
        internal MenuTextValidator(ILocalisationFiles files, DialogueMarkupValidator markup)
        {
            m_Files  = files;
            m_Markup = markup;
        }

        private DialogueMarkupValidator Markup => m_Markup ??= new DialogueMarkupValidator();

        bool IMenuTextValidator.Holds(string key) => m_Files.HasKey(key);

        string[] ISheetTexts.DescriptionProblems(string key, bool hasFirst, bool hasSecond)
        {
            return ProblemsOf(key, Amounts(hasFirst, hasSecond), null, false);
        }

        string[] ISheetTexts.NoticeProblems(string key, bool hasName, bool hasFirst, bool hasSecond)
        {
            return ProblemsOf(key, Amounts(hasFirst, hasSecond), hasName ? DialogueMarkup.NAME : null, false);
        }

        string[] IMenuTextValidator.Problems(string key) => ProblemsOf(key, null, null, false);

        string[] IMenuTextValidator.MessageProblems(string key) => ProblemsOf(key, null, null, true);

        string[] IMenuTextValidator.PlainProblems(string key)
        {
            List<string> problems = new List<string>();

            for (int i = 0; i < m_Files.Languages.Length; i++)
            {
                if (m_Files.TryGetText(key, m_Files.Languages[i], out string text) && DialogueMarkup.HoldsCommand(text))
                {
                    problems.Add($"{m_Files.Languages[i]}: it holds a command, but is shown as written, braces and all");
                }
            }

            return problems.ToArray();
        }

        string[] IMenuTextValidator.KeysShown(string key)
        {
            List<string> shown = new List<string>();

            for (int i = 0; i < m_Files.Languages.Length; i++)
            {
                if (TryGetMarkup(key, m_Files.Languages[i], out string text))
                {
                    string[] keys = Markup.KeysIn(text);

                    for (int j = 0; j < keys.Length; j++)
                    {
                        if (!shown.Contains(keys[j]))
                        {
                            shown.Add(keys[j]);
                        }
                    }
                }
            }

            return shown.ToArray();
        }

        // Any number stands for one there is.
        private static long?[] Amounts(bool hasFirst, bool hasSecond)
        {
            return new[] { hasFirst ? 0 : (long?)null, hasSecond ? 0 : (long?)null };
        }

        private string[] ProblemsOf(string key, IReadOnlyList<long?> amounts, string name, bool isMessage)
        {
            List<string> problems = new List<string>();

            for (int i = 0; i < m_Files.Languages.Length; i++)
            {
                string language = m_Files.Languages[i];

                if (!TryGetMarkup(key, language, out string text))
                {
                    continue;
                }

                string[] found = isMessage ? ProblemsOfMessage(text, language) : Markup.ValidateMenuText(text, language, amounts, name);

                for (int j = 0; j < found.Length; j++)
                {
                    problems.Add($"{language}: {found[j]}");
                }

                AddShownProblems(problems, language, Markup.KeysIn(text));
            }

            return problems.ToArray();
        }

        private string[] ProblemsOfMessage(string text, string language)
        {
            IDialogueMarkupValidator markup = Markup;

            return markup.ValidateMessage(text, language);
        }

        // What a text puts in is shown as written, so a command of its own would be too.
        private void AddShownProblems(List<string> problems, string language, string[] keys)
        {
            for (int i = 0; i < keys.Length; i++)
            {
                if (!m_Files.HasKey(keys[i]))
                {
                    problems.Add($"{language}: it names [{keys[i]}], which no sheet holds");
                }
                else if (m_Files.TryGetText(keys[i], language, out string words) && DialogueMarkup.HoldsCommand(words))
                {
                    problems.Add($"{language}: it names [{keys[i]}], whose own words hold a command, which is shown as written there");
                }
            }
        }

        // Most texts have no command, and finding what one may name searches the project.
        private bool TryGetMarkup(string key, string language, out string text)
        {
            return m_Files.TryGetText(key, language, out text) && text.IndexOfAny(m_Braces) >= 0;
        }
    }
}
