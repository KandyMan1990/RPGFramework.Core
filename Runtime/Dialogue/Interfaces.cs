using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Dialogue
{
    /// <summary>
    /// How a window plays its text through: page by page with a press to go on, ending on a choice, or typed and left
    /// up without the player's answer.
    /// </summary>
    public interface IDialogueFlow
    {
        /// <summary>How the window takes the player's press, as it is opened in the input context.</summary>
        DialogueWindowKind Kind { get; }

        /// <summary>
        /// Plays the dialogue in the window, opened in the input context, reading presses from it, until it is done or
        /// <paramref name="close" /> is cancelled.
        /// </summary>
        Task RunAsync(IDialogueWindow window, string[] dialogues, DialogueInputContext inputContext, CancellationToken close);
    }

    /// <summary>
    /// One dialogue window: placed, styled and opened, its frame, its text typed out and any choices shown a page at a
    /// time as a flow drives it, then closed and destroyed when done. It plays no sound: it reports the cursor moving
    /// between choices, and the flow decides what is heard.
    /// </summary>
    public interface IDialogueWindow
    {
        /// <summary>The player moved the cursor to another choice.</summary>
        event Action OnCursorMoved;

        /// <summary>Whether a press finishes the typing early, as <see cref="SetMessageSkip" /> last said.</summary>
        bool PressFinishesTyping { get; }

        /// <summary>Shrinks the window shut and clears its text and choices.</summary>
        Task AnimateWindowClosedAsync();

        /// <summary>Grows the window open at its rect.</summary>
        Task AnimateWindowOpenAsync();

        /// <summary>Removes the window from the screen for good.</summary>
        void Destroy();

        /// <summary>The choice the player answered with, counting from 0.</summary>
        byte GetSelectedChoice();

        /// <summary>
        /// Answers the question with the focused choice, as a confirm press does. A question is answered once.
        /// </summary>
        void ChooseFocusedChoice();

        /// <summary>
        /// Completes once the question is answered: a click or a submit on a choice, or
        /// <see cref="ChooseFocusedChoice" />.
        /// </summary>
        Task WaitForChoiceAsync();

        /// <summary>Builds the window, hidden, in the container, from the provider's layout.</summary>
        void Init(VisualElement container);

        /// <summary>
        /// Types the page's text, then each choice in turn; done when everything is shown, the starting choice focused
        /// and the choices taking the cursor.
        /// </summary>
        Task RunAsync();

        /// <summary>
        /// The answers the page offers, typed after its text, the cursor starting on <paramref name="startingChoice" />;
        /// none for a page without a question.
        /// </summary>
        void SetChoices(ReadOnlySpan<string> choices, byte startingChoice);

        /// <summary>Moves the cursor to a choice, as cancel does to a question's cancel answer: not reported as a move.</summary>
        void FocusChoice(byte index);

        /// <summary>The values the text's variable markup shows, by index.</summary>
        void SetMessageVariables(IReadOnlyList<int> variables);

        /// <summary>
        /// How fast the text types, as the player's message speed setting: 0 at the game's slowest,
        /// <see cref="Memory.CoreVariables.MESSAGE_SPEED_SLOWEST" />, 1 at its fastest,
        /// <see cref="Memory.CoreVariables.MESSAGE_SPEED_FASTEST" />, and in a straight line between them. Until it is
        /// called, the text types at the middle of the range.
        /// </summary>
        void SetMessageSpeed(float messageSpeed);

        /// <summary>
        /// How fast the text types, in characters a second, whatever the player's message speed: for text timed to
        /// something else, such as music. It applies at once, to text already typing. <see cref="SetMessageSpeed" />
        /// gives the player's speed back.
        /// </summary>
        void SetCharactersPerSecond(float charactersPerSecond);

        /// <summary>
        /// Whether a press finishes the typing early, up to its next wait: <see cref="MessageSkip.GamesChoice" />, the
        /// game's policy, until it is called. It applies at once, to text already typing.
        /// </summary>
        void SetMessageSkip(MessageSkip skip);

        /// <summary>Where the window sits on screen, and how big it is when open.</summary>
        void SetRect(RectInt rect);

        /// <summary>
        /// Opens the window at a point and sized to this message rather than to a rectangle: its widest line and the page
        /// with the most lines, a question's answers included, kept on the screen.
        /// </summary>
        void FitToText(Vector2Int position, string message, ReadOnlySpan<string> answers);

        /// <summary>Which look the window takes — spoken, thought, caption — as a USS class on it.</summary>
        void SetStyle(DialogueWindowStyle style);

        /// <summary>
        /// Shows or hides the marker that says there is another page, as a page waits to be turned to it; a window whose
        /// layout has no <c>NextPage</c> element, as Core's own has not, shows none.
        /// </summary>
        void SetNextPageMarkerShown(bool shown);

        /// <summary>
        /// Shows a page, its speaker's name on the first line, ready to type. The names, words and numbers it shows are
        /// the game's as it opens, whatever changes while it is read.
        /// </summary>
        /// <param name="dialoguePage">The page, its speaker with it.</param>
        /// <param name="isLast">Whether the line ends with it, a question's answers typed after it.</param>
        void SetText(DialoguePage dialoguePage, bool isLast);

        /// <summary>
        /// Whether the typing has passed a mark, <c>{Mark Slam}</c>, on this page, an answer or a page turned already. True
        /// too once the whole line has typed, so nothing is left waiting for a mark the line does not have.
        /// </summary>
        /// <param name="mark">The hash of the mark's name.</param>
        bool HasTypedPast(ulong mark);

        /// <summary>
        /// Finishes the typing up to its next wait, which then counts down, or to the end where no wait is left, as a
        /// press asks. A press while a wait counts down does nothing.
        /// </summary>
        void SkipToNextWait();

        /// <summary>Finishes the typing at once, every wait left skipped, as a script closing the window asks.</summary>
        void SkipToAnimationEnd();
    }
}
