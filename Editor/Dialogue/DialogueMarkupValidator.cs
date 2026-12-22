using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Input;

namespace RPGFramework.Core.Editor.Dialogue
{
    /// <summary>
    /// <see cref="IDialogueMarkupValidator" /> against the styles dialogue uses in play — those on the project's dialogue
    /// window UI provider, or failing that the first styles asset in the project — and the project's input actions.
    /// </summary>
    public sealed class DialogueMarkupValidator : IDialogueMarkupValidator
    {
        private readonly IDialogueTextStyles m_Styles;
        private readonly IButtonNames        m_Buttons;

        public DialogueMarkupValidator()
        {
            m_Styles  = ProjectDialogueStyles.Find();
            m_Buttons = new ProjectButtonNames();
        }

        string[] IDialogueMarkupValidator.Validate(string source)
        {
            return DialogueMarkup.Validate(source, m_Styles, m_Buttons);
        }
    }
}
