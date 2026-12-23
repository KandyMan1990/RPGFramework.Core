using System.Collections.Generic;
using RPGFramework.Core.Input;
using UnityEngine.TextCore.Text;

namespace RPGFramework.Core.Dialogue
{
    /// <summary>What a line of dialogue is read against: everything its commands can name.</summary>
    internal sealed class DialogueMarkupContext
    {
        /// <summary>The message variables; missing slots read as 0, and null is none.</summary>
        internal IReadOnlyList<int> Variables { get; }

        /// <summary>The named styles; null means none are declared.</summary>
        internal IDialogueTextStyles Styles { get; }

        /// <summary>What the player's buttons are called; null means there are no actions to name.</summary>
        internal IButtonNames Buttons { get; }

        /// <summary>The sprites the text is drawn with; null means buttons and icons are shown by name.</summary>
        internal SpriteAsset Icons { get; }

        internal IDialogueWords Words { get; }

        internal DialogueMarkupContext(IReadOnlyList<int> variables, IDialogueTextStyles styles, IButtonNames buttons, SpriteAsset icons, IDialogueWords words)
        {
            Variables = variables;
            Styles    = styles;
            Buttons   = buttons;
            Icons     = icons;
            Words     = words;
        }
    }
}
