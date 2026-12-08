using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Dialogue.UI
{
    /// <summary>
    /// The dialogue window's layout and the text styles, set by the game. How fast its text types is the variable map's
    /// range, <see cref="Memory.CoreVariables.MESSAGE_SPEED_SLOWEST" /> to
    /// <see cref="Memory.CoreVariables.MESSAGE_SPEED_FASTEST" />, and how long it takes to open and close the map's
    /// <see cref="Memory.CoreVariables.MESSAGE_WINDOW_SECONDS" />.
    /// </summary>
    public interface IDialogueWindowUIProvider
    {
        /// <summary>The layout a window of this kind is built from.</summary>
        VisualTreeAsset Get<T>() where T : IDialogueWindow;

        /// <summary>The named styles dialogue markup can use, such as <c>{Location}</c>.</summary>
        DialogueTextStyles TextStyles { get; }
    }
}
