using System.Collections.Generic;
using RPGFramework.Core.Input;
using UnityEngine.TextCore.Text;

namespace RPGFramework.Core.Dialogue
{
    /// <summary>What a message, or a menu's text, is read against: everything its commands can name.</summary>
    internal sealed class DialogueMarkupContext
    {
        /// <summary>
        /// Whether it is a menu's text, all of it shown at once: the typing's commands do nothing in it, and it has no
        /// message variables.
        /// </summary>
        internal bool InMenu { get; }

        /// <summary>The message variables; missing slots read as 0, and null is none.</summary>
        internal IReadOnlyList<int> Variables { get; }

        /// <summary>
        /// The two numbers given to the effect of what the text describes, an item or a spell; null for one it is not given,
        /// and for text describing neither.
        /// </summary>
        internal IReadOnlyList<long?> Amounts { get; }

        /// <summary>The name <c>{Name}</c> shows, whom something was used on; null for text about no one.</summary>
        internal string Name { get; }

        /// <summary>The named styles; null means none are declared.</summary>
        internal IDialogueTextStyles Styles { get; }

        /// <summary>What the player's buttons are called; null means there are no actions to name.</summary>
        internal IButtonNames Buttons { get; }

        /// <summary>The sprites the text is drawn with; null means buttons and icons are shown by name.</summary>
        internal SpriteAsset Icons { get; }

        internal IDialogueWords Words { get; }

        /// <summary>A message's.</summary>
        internal DialogueMarkupContext(IReadOnlyList<int> variables, IDialogueTextStyles styles, IButtonNames buttons, SpriteAsset icons, IDialogueWords words)
            : this(false, variables, null, null, styles, buttons, icons, words)
        {
        }

        private DialogueMarkupContext(bool                 inMenu,
                                      IReadOnlyList<int>   variables,
                                      IReadOnlyList<long?> amounts,
                                      string               name,
                                      IDialogueTextStyles  styles,
                                      IButtonNames         buttons,
                                      SpriteAsset          icons,
                                      IDialogueWords       words)
        {
            InMenu    = inMenu;
            Variables = variables;
            Amounts   = amounts;
            Name      = name;
            Styles    = styles;
            Buttons   = buttons;
            Icons     = icons;
            Words     = words;
        }

        /// <summary>A menu's text's.</summary>
        internal static DialogueMarkupContext InAMenu(IReadOnlyList<long?> amounts, string name, IDialogueTextStyles styles, IButtonNames buttons, SpriteAsset icons, IDialogueWords words)
        {
            return new DialogueMarkupContext(true, null, amounts, name, styles, buttons, icons, words);
        }

#if UNITY_EDITOR
        /// <summary>Text's that is read before it can be told what it is for, which may be a message or describe anything.</summary>
        internal static DialogueMarkupContext Anywhere(IDialogueTextStyles styles, IButtonNames buttons, SpriteAsset icons, IDialogueWords words)
        {
            return new DialogueMarkupContext(false, null, new long?[] { 0, 0 }, DialogueMarkup.NAME, styles, buttons, icons, words);
        }
#endif
    }
}
