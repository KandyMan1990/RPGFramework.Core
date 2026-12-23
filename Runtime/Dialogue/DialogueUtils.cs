using System;
using System.Threading;
using System.Threading.Tasks;

namespace RPGFramework.Core.Dialogue
{
    internal static class DialogueUtils
    {
        internal static DialogueBlock ParseIntoPages(string dialogue)
        {
            DialogueBlock block = new DialogueBlock(CountPages(dialogue));
            int           start = 0;

            for (int i = 0; i < block.Pages.Length; i++)
            {
                FindPageEnd(dialogue, start, out int end, out int next, out bool isMarked);

                block.AddPage(i, ToPage(dialogue.AsSpan(start, end - start), isMarked));

                start = next;
            }

            return block;
        }

        private static int CountPages(string dialogue)
        {
            int count = 1;
            int start = 0;

            while (FindPageEnd(dialogue, start, out int _, out int next, out bool _))
            {
                count++;
                start = next;
            }

            return count;
        }

        /// <summary>
        /// Where the page starting at <paramref name="start" /> ends, where the one after it starts, and whether it is
        /// turned with the marker showing.
        /// </summary>
        /// <returns>False for the last page.</returns>
        private static bool FindPageEnd(string dialogue, int start, out int end, out int next, out bool isMarked)
        {
            for (int i = start; i < dialogue.Length; i++)
            {
                if (dialogue[i] != '{')
                {
                    continue;
                }

                // A literal brace.
                if (i + 1 < dialogue.Length && dialogue[i + 1] == '{')
                {
                    i++;
                    continue;
                }

                int close = dialogue.IndexOf('}', i);

                if (close < 0)
                {
                    break;
                }

                if (IsNewPage(dialogue.AsSpan(i + 1, close - i - 1), out isMarked))
                {
                    end  = i;
                    next = close + 1;

                    return true;
                }

                i = close;
            }

            end      = dialogue.Length;
            next     = dialogue.Length;
            isMarked = true;

            return false;
        }

        private static bool IsNewPage(ReadOnlySpan<char> command, out bool isMarked)
        {
            ReadOnlySpan<char> written = Trim(command);

            isMarked = true;

            if (!written.StartsWith(DialogueMarkup.NEW_PAGE))
            {
                return false;
            }

            ReadOnlySpan<char> argument = written[DialogueMarkup.NEW_PAGE.Length..];

            isMarked = argument.IsEmpty;

            return isMarked || argument[0] == ' ' && Trim(argument).SequenceEqual(DialogueMarkup.UNMARKED);
        }

        private static DialoguePage ToPage(ReadOnlySpan<char> written, bool isMarked)
        {
            ReadOnlySpan<char> text    = Trim(written);
            ReadOnlySpan<char> speaker = default;

            if (!text.IsEmpty && text[0] == '[')
            {
                int end = text.IndexOf(']');

                if (end > 0)
                {
                    speaker = text[1..end];
                    text    = TrimStart(text[(end + 1)..]);
                }
            }

            return new DialoguePage(speaker.ToString(), text.ToString(), isMarked);
        }

        /// <summary>
        /// A page the player reads, then turns with a press while the window has the focus — or, the last, closes with
        /// one wherever the focus is.
        /// </summary>
        internal static async Task RunPageAsync(IDialogueWindow window, DialoguePage dialoguePage, DialogueInputContext inputContext, CancellationToken close, bool isLast)
        {
            Task closedTask = WhenClosed(close);

            if (await TypePageAsync(window, dialoguePage, inputContext, closedTask, isLast, true))
            {
                return;
            }

            Task press = isLast ? inputContext.WaitForPressAsync() : inputContext.WaitForFocusedPressAsync(window);

            window.SetNextPageMarkerShown(!isLast && dialoguePage.IsMarked);

            await Task.WhenAny(press, closedTask);
        }

        /// <summary>
        /// A page of a background window, typed at its speed whatever a press does, as the press is the field's, then
        /// turned with a press while the window has the focus. The last stays up until a script closes it, or a press
        /// does once a script waits for it.
        /// </summary>
        /// <returns>False once the window is closed.</returns>
        internal static async Task<bool> RunBackgroundPageAsync(IDialogueWindow window, DialoguePage dialoguePage, DialogueInputContext inputContext, CancellationToken close, bool isLast)
        {
            Task closedTask = WhenClosed(close);

            if (await TypePageAsync(window, dialoguePage, inputContext, closedTask, isLast, false))
            {
                return false;
            }

            Task press = isLast ? inputContext.WaitForPressToCloseAsync(window) : inputContext.WaitForFocusedPressAsync(window);

            window.SetNextPageMarkerShown(!isLast && dialoguePage.IsMarked);

            return await Task.WhenAny(press, closedTask) != closedTask;
        }

        /// <summary>
        /// A page asking a question, its choices set: answered by a confirm press, with the focused choice, or by a
        /// click or a submit on a choice. A cancel press while it waits calls <paramref name="cancelled" />, if given.
        /// </summary>
        /// <returns>True once answered, false if the window was closed first.</returns>
        internal static async Task<bool> RunQuestionPageAsync(IDialogueWindow window, DialoguePage dialoguePage, DialogueInputContext inputContext, CancellationToken close, Action cancelled)
        {
            Task closedTask = WhenClosed(close);

            if (await TypePageAsync(window, dialoguePage, inputContext, closedTask, true, true))
            {
                return false;
            }

            Task choiceTask = window.WaitForChoiceAsync();

            while (true)
            {
                Task confirmTask = inputContext.WaitForFocusedPressAsync(window);
                Task cancelTask  = inputContext.WaitForCancelAsync(window);
                Task completed   = await Task.WhenAny(confirmTask, cancelTask, choiceTask, closedTask);

                if (completed == cancelTask)
                {
                    cancelled?.Invoke();
                    continue;
                }

                if (completed == confirmTask)
                {
                    window.ChooseFocusedChoice();
                }

                return completed != closedTask;
            }
        }

        // Where a press may finish the page and the window says so, each press while it types finishes it up to its next
        // wait, rather than moving on; a close finishes it at once. True if the window was closed.
        private static async Task<bool> TypePageAsync(IDialogueWindow window, DialoguePage dialoguePage, DialogueInputContext inputContext, Task closedTask, bool isLast, bool pressFinishes)
        {
            window.SetText(dialoguePage, isLast);
            window.SetNextPageMarkerShown(false);

            Task animationTask = window.RunAsync();

            while (true)
            {
                Task completed = pressFinishes
                                     ? await Task.WhenAny(animationTask, inputContext.WaitForFocusedPressAsync(window), closedTask)
                                     : await Task.WhenAny(animationTask, closedTask);

                if (completed == animationTask)
                {
                    return false;
                }

                if (completed == closedTask)
                {
                    window.SkipToAnimationEnd();
                    await animationTask;

                    return true;
                }

                if (window.PressFinishesTyping)
                {
                    window.SkipToNextWait();
                }
            }
        }

        private static Task WhenClosed(CancellationToken close)
        {
            TaskCompletionSource<bool> closed = new TaskCompletionSource<bool>();

            close.Register(() => closed.TrySetResult(true));

            Task task = closed.Task;

            return task;
        }

        private static ReadOnlySpan<char> Trim(ReadOnlySpan<char> span)
        {
            return TrimEnd(TrimStart(span));
        }

        private static ReadOnlySpan<char> TrimStart(ReadOnlySpan<char> span)
        {
            int i = 0;
            while (i < span.Length && char.IsWhiteSpace(span[i]))
            {
                i++;
            }

            return span[i..];
        }

        private static ReadOnlySpan<char> TrimEnd(ReadOnlySpan<char> span)
        {
            int i = span.Length - 1;
            while (i >= 0 && char.IsWhiteSpace(span[i]))
            {
                i--;
            }

            return span[..(i + 1)];
        }
    }
}
