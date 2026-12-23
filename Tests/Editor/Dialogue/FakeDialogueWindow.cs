using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RPGFramework.Core.Dialogue;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>
    /// A window that shows everything at once unless its typing is held, answered when the choice it is given
    /// completes, noting where its cursor starts and where it is moved, and how often it is asked to skip its typing.
    /// A press finishes its typing only where it is told <see cref="MessageSkip.OnPress" />.
    /// </summary>
    internal sealed class FakeDialogueWindow : IDialogueWindow
    {
        event Action IDialogueWindow.OnCursorMoved
        {
            add => m_OnCursorMoved += value;
            remove => m_OnCursorMoved -= value;
        }

        internal const int NOT_MOVED = -1;

        private readonly Task m_Choice;

        private byte                       m_StartingChoice;
        private int                        m_MovedTo;
        private TaskCompletionSource<bool> m_Typing;
        private MessageSkip                m_Skip;
        private int                        m_SkipsToNextWait;
        private int                        m_SkipsToEnd;
        private bool                       m_IsMarked;

        private event Action m_OnCursorMoved;

        internal FakeDialogueWindow(Task choice)
        {
            m_Choice          = choice;
            m_StartingChoice  = 0;
            m_MovedTo         = NOT_MOVED;
            m_Typing          = null;
            m_Skip            = MessageSkip.GamesChoice;
            m_SkipsToNextWait = 0;
            m_SkipsToEnd      = 0;
            m_IsMarked        = false;
        }

        bool IDialogueWindow.PressFinishesTyping => m_Skip == MessageSkip.OnPress;

        internal byte StartingChoice => m_StartingChoice;

        /// <summary>The choice the cursor was last moved to, or <see cref="NOT_MOVED" />.</summary>
        internal int MovedTo => m_MovedTo;

        /// <summary>How often a press has asked it to finish its typing up to its next wait.</summary>
        internal int SkipsToNextWait => m_SkipsToNextWait;

        /// <summary>How often it has been asked to finish its typing at once.</summary>
        internal int SkipsToEnd => m_SkipsToEnd;

        /// <summary>Whether it shows the marker that says there is another page.</summary>
        internal bool IsMarked => m_IsMarked;

        /// <summary>Its pages type until <see cref="FinishTyping" />, rather than at once.</summary>
        internal void HoldTyping()
        {
            m_Typing = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        }

        /// <summary>The page held typing has typed.</summary>
        internal void FinishTyping()
        {
            m_Typing?.TrySetResult(true);
        }

        /// <summary>The player moving the cursor to another answer.</summary>
        internal void MoveCursor()
        {
            m_OnCursorMoved?.Invoke();
        }

        Task IDialogueWindow.AnimateWindowClosedAsync() => Task.CompletedTask;

        Task IDialogueWindow.AnimateWindowOpenAsync() => Task.CompletedTask;

        void IDialogueWindow.Destroy() { }

        byte IDialogueWindow.GetSelectedChoice() => 0;

        void IDialogueWindow.ChooseFocusedChoice() { }

        Task IDialogueWindow.WaitForChoiceAsync() => m_Choice;

        void IDialogueWindow.Init(VisualElement container) { }

        Task IDialogueWindow.RunAsync() => m_Typing == null ? Task.CompletedTask : m_Typing.Task;

        void IDialogueWindow.SetChoices(ReadOnlySpan<string> choices, byte startingChoice) => m_StartingChoice = startingChoice;

        void IDialogueWindow.FocusChoice(byte index) => m_MovedTo = index;

        void IDialogueWindow.SetMessageVariables(IReadOnlyList<int> variables) { }

        void IDialogueWindow.SetMessageSpeed(float messageSpeed) { }

        void IDialogueWindow.SetCharactersPerSecond(float charactersPerSecond) { }

        void IDialogueWindow.SetMessageSkip(MessageSkip skip) => m_Skip = skip;

        void IDialogueWindow.SetRect(RectInt rect) { }

        void IDialogueWindow.FitToText(Vector2Int position, string message, ReadOnlySpan<string> answers) { }

        void IDialogueWindow.SetStyle(DialogueWindowStyle style) { }

        void IDialogueWindow.SetNextPageMarkerShown(bool shown) => m_IsMarked = shown;

        void IDialogueWindow.SetText(DialoguePage dialoguePage, bool isLast) { }

        bool IDialogueWindow.HasTypedPast(ulong mark) => false;

        void IDialogueWindow.SkipToNextWait() => m_SkipsToNextWait++;

        void IDialogueWindow.SkipToAnimationEnd() => m_SkipsToEnd++;
    }
}
