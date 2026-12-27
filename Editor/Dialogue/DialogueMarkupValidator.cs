using System.Collections.Generic;
using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Input;
using UnityEngine.TextCore.Text;

namespace RPGFramework.Core.Editor.Dialogue
{
    /// <summary>
    /// <see cref="IDialogueMarkupValidator" /> against the styles dialogue uses in play — those on the project's dialogue
    /// window UI provider, or failing that the first styles asset in the project — and the project's input actions,
    /// characters, variables, icons and commands of its own.
    /// </summary>
    public sealed class DialogueMarkupValidator : IDialogueMarkupValidator
    {
        private readonly ProjectDialogueWords  m_Words;
        private readonly IDialogueTextStyles   m_Styles;
        private readonly IButtonNames          m_Buttons;
        private readonly SpriteAsset           m_Icons;
        private readonly DialogueMarkupContext m_Anywhere;
        private readonly DialogueMarkupContext m_InAMessage;

        public DialogueMarkupValidator() : this(ProjectDialogueWords.Find(null), ProjectDialogueStyles.Find(), new ProjectButtonNames(), ProjectDialogueIcons.Find())
        {
        }

        internal DialogueMarkupValidator(ProjectDialogueWords words, IDialogueTextStyles styles, IButtonNames buttons, SpriteAsset icons)
        {
            m_Words      = words;
            m_Styles     = styles;
            m_Buttons    = buttons;
            m_Icons      = icons;
            m_Anywhere   = DialogueMarkupContext.Anywhere(styles, buttons, icons, words);
            m_InAMessage = new DialogueMarkupContext(null, styles, buttons, icons, words);
        }

        string[] IDialogueMarkupValidator.Validate(string source, string language)
        {
            m_Words.Language = language;

            return DialogueMarkup.Validate(source, m_Anywhere);
        }

        string[] IDialogueMarkupValidator.ValidateMessage(string source, string language)
        {
            m_Words.Language = language;

            return DialogueMarkup.Validate(source, m_InAMessage);
        }

        string[] IDialogueMarkupValidator.ValidateNotice(string source, string language, bool hasName)
        {
            // Any number stands for the one it is given.
            return ValidateMenuText(source, language, new long?[] { 0, null }, hasName ? DialogueMarkup.NAME : null);
        }

        bool IDialogueMarkupValidator.HoldsCommand(string source) => DialogueMarkup.HoldsCommand(source);

        string[] IDialogueMarkupValidator.KeysShown(string source) => KeysIn(source);

        string[] IDialogueMarkupValidator.MarksIn(string source)
        {
            return DialogueMarkup.MarksIn(source, m_Anywhere);
        }

        internal string[] KeysIn(string source)
        {
            m_Words.ForgetKeys();

            DialogueMarkup.Validate(source, m_Anywhere);

            return m_Words.KeysShown;
        }

        /// <summary>
        /// What is wrong with a menu's text, <paramref name="amounts" /> being null for one that can show no <c>{Amount}</c>, and
        /// <paramref name="name" /> for one that can show no <c>{Name}</c>.
        /// </summary>
        internal string[] ValidateMenuText(string source, string language, IReadOnlyList<long?> amounts, string name)
        {
            m_Words.Language = language;

            return DialogueMarkup.ValidateMenuText(source, DialogueMarkupContext.InAMenu(amounts, name, m_Styles, m_Buttons, m_Icons, m_Words));
        }
    }
}
