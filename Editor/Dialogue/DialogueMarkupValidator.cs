using RPGFramework.Core.Dialogue;

namespace RPGFramework.Core.Editor.Dialogue
{
    /// <summary>
    /// <see cref="IDialogueMarkupValidator" /> against the styles dialogue uses in play — those on the project's dialogue
    /// window UI provider, or failing that the first styles asset in the project — and the project's input actions,
    /// characters, icons and commands of its own.
    /// </summary>
    public sealed class DialogueMarkupValidator : IDialogueMarkupValidator
    {
        private readonly ProjectDialogueWords  m_Words;
        private readonly DialogueMarkupContext m_Context;

        public DialogueMarkupValidator()
        {
            m_Words   = ProjectDialogueWords.Find(null);
            m_Context = new DialogueMarkupContext(null, ProjectDialogueStyles.Find(), new ProjectButtonNames(), ProjectDialogueIcons.Find(), m_Words);
        }

        string[] IDialogueMarkupValidator.Validate(string source, string language)
        {
            m_Words.Language = language;

            return DialogueMarkup.Validate(source, m_Context);
        }

        string[] IDialogueMarkupValidator.KeysShown(string source)
        {
            m_Words.ForgetKeys();

            DialogueMarkup.Validate(source, m_Context);

            return m_Words.KeysShown;
        }

        string[] IDialogueMarkupValidator.MarksIn(string source)
        {
            return DialogueMarkup.MarksIn(source, m_Context);
        }
    }
}
