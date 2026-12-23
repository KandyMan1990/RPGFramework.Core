using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RPGFramework.Core.Dialogue.UI;
using RPGFramework.Core.Input;
using RPGFramework.Core.Store;
using RPGFramework.Core.UI;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Dialogue
{
    internal sealed class DialogueWindow : IDialogueWindow
    {
        event Action IDialogueWindow.OnCursorMoved
        {
            add => m_OnCursorMoved += value;
            remove => m_OnCursorMoved -= value;
        }

        private const string TEXT      = "Text";
        private const string NEXT_PAGE = "NextPage";

        private const string STYLE_CLASS_PREFIX = "dialogue-window--";

        private const string FITTED_CLASS = "dialogue-window--fitted";

        private const string SAMPLE_ANSWER = "X";

        private const string UI_LABEL_CLASS = "rpg-ui-label";

        private const float MIDDLE_MESSAGE_SPEED = 0.5f;

        private readonly IDialogueWindowUIProvider m_DialogueWindowUIProvider;
        private readonly IMessageSpeedStore        m_MessageSpeedStore;
        private readonly IButtonPromptService      m_ButtonPrompts;
        private readonly IDialogueWords            m_Words;
        private readonly DialogueTextStyles        m_TextStyles;

        private event Action m_OnCursorMoved;

        private RectInt                     m_Rect;
        private Vector2Int                  m_FitPosition;
        private string                      m_FitMessage;
        private string[]                    m_FitAnswers;
        private DialoguePage                m_Page;
        private IDialogueWords              m_PageWords;
        private int[]                       m_PageVariables;
        private bool                        m_IsLastPage;
        private bool                        m_LineTyped;
        private bool                        m_ButtonsChanged;
        private bool                        m_SkipRequested;
        private bool                        m_SkipToWaitRequested;
        private MessageSkip                 m_Skip;
        private Label                       m_Text;
        private DialogueTextView            m_TextView;
        private VisualElement               m_NextPage;
        private VisualElement               m_UIInstance;
        private Label[]                     m_Choices;
        private DialogueTextView[]          m_ChoiceViews;
        private string[]                    m_ChoiceTexts;
        private byte                        m_SelectedIndex;
        private TaskCompletionSource<bool>  m_Chosen;
        private SelectionScope              m_Selection;
        private IReadOnlyList<int>          m_MessageVariables;
        private DialogueWindowStyle         m_Style;
        private IVisualElementScheduledItem m_Ticker;
        private float                       m_CharactersPerSecond;

        public DialogueWindow(IDialogueWindowUIProvider uiProvider, IMessageSpeedStore messageSpeedStore, IButtonPromptService buttonPrompts, IDialogueWords words)
        {
            m_DialogueWindowUIProvider = uiProvider;
            m_MessageSpeedStore        = messageSpeedStore;
            m_ButtonPrompts            = buttonPrompts;
            m_Words                    = words;
            m_TextStyles               = uiProvider.TextStyles;
            m_Choices                  = Array.Empty<Label>();
            m_ChoiceViews              = Array.Empty<DialogueTextView>();
            m_ChoiceTexts              = Array.Empty<string>();
            m_FitAnswers               = Array.Empty<string>();
            m_Chosen                   = NewChosen();
            m_CharactersPerSecond      = messageSpeedStore.GetCharactersPerSecond(MIDDLE_MESSAGE_SPEED);
            m_Skip                     = MessageSkip.GamesChoice;
        }

        bool IDialogueWindow.PressFinishesTyping => m_Skip == MessageSkip.GamesChoice ? m_MessageSpeedStore.PressFinishesTyping : m_Skip == MessageSkip.OnPress;

        async Task IDialogueWindow.AnimateWindowClosedAsync()
        {
            m_Selection.SetInputEnabled(false);

            for (int i = 0; i < m_Choices.Length; i++)
            {
                m_ChoiceViews[i].Clear();
                m_Choices[i].RemoveFromHierarchy();
            }

            m_Choices     = Array.Empty<Label>();
            m_ChoiceViews = Array.Empty<DialogueTextView>();
            m_ChoiceTexts = Array.Empty<string>();

            m_TextView.Clear();
            ShowNextPageMarker(false);
            m_UIInstance.RemoveFromClassList(FITTED_CLASS);

            float targetX  = m_Rect.x + (m_Rect.width  / 2f);
            float targetY  = m_Rect.y + (m_Rect.height / 2f);
            float seconds  = m_MessageSpeedStore.WindowSeconds;
            float progress = StartProgress(seconds);

            while (progress < 1f)
            {
                float x      = math.lerp(m_Rect.x,      targetX, progress);
                float y      = math.lerp(m_Rect.y,      targetY, progress);
                float width  = math.lerp(m_Rect.width,  0f,      progress);
                float height = math.lerp(m_Rect.height, 0f,      progress);

                m_UIInstance.style.left   = x;
                m_UIInstance.style.top    = y;
                m_UIInstance.style.width  = width;
                m_UIInstance.style.height = height;

                progress += Time.unscaledDeltaTime / seconds;

                await Awaitable.NextFrameAsync();
            }

            m_UIInstance.style.width  = 0f;
            m_UIInstance.style.height = 0f;
        }

        async Task IDialogueWindow.AnimateWindowOpenAsync()
        {
            if (m_FitMessage != null)
            {
                await FitRectToTextAsync();
            }

            m_UIInstance.style.left   = m_Rect.x;
            m_UIInstance.style.top    = m_Rect.y;
            m_UIInstance.style.width  = 0f;
            m_UIInstance.style.height = 0f;

            m_UIInstance.style.display = DisplayStyle.Flex;

            float seconds  = m_MessageSpeedStore.WindowSeconds;
            float progress = StartProgress(seconds);

            while (progress < 1f)
            {
                float x = math.lerp(0f, m_Rect.width,  progress);
                float y = math.lerp(0f, m_Rect.height, progress);

                m_UIInstance.style.width  = x;
                m_UIInstance.style.height = y;

                progress += Time.unscaledDeltaTime / seconds;

                await Awaitable.NextFrameAsync();
            }

            m_UIInstance.style.width  = m_Rect.width;
            m_UIInstance.style.height = m_Rect.height;

            if (m_FitMessage != null)
            {
                m_UIInstance.AddToClassList(FITTED_CLASS);
            }
        }

        void IDialogueWindow.Destroy()
        {
            m_ButtonPrompts.OnChanged -= OnButtonsChanged;

            m_Ticker.Pause();
            m_UIInstance.RemoveFromHierarchy();
            m_UIInstance = null;
        }

        byte IDialogueWindow.GetSelectedChoice()
        {
            return m_SelectedIndex;
        }

        void IDialogueWindow.ChooseFocusedChoice()
        {
            Choose(m_SelectedIndex);
        }

        Task IDialogueWindow.WaitForChoiceAsync()
        {
            return m_Chosen.Task;
        }

        void IDialogueWindow.Init(VisualElement container)
        {
            m_UIInstance               = CloneWindow(container);
            m_UIInstance.style.display = DisplayStyle.None;

            m_Text      = m_UIInstance.Q<Label>(TEXT);
            m_Text.text = string.Empty;
            m_TextView  = new DialogueTextView(m_Text);
            m_NextPage  = m_UIInstance.Q<VisualElement>(NEXT_PAGE);

            ShowNextPageMarker(false);
            ApplyStyle(m_UIInstance);

            m_Selection = new SelectionScope(m_UIInstance);

            m_Selection.Moved         += OnSelectionMoved;
            m_ButtonPrompts.OnChanged += OnButtonsChanged;

            m_Ticker = m_UIInstance.schedule.Execute(Tick).Every(0);
        }

        async Task IDialogueWindow.RunAsync()
        {
            await TypeAsync(m_TextView);

            if (m_Choices.Length > 0)
            {
                for (int i = 0; i < m_Choices.Length; i++)
                {
                    m_Choices[i].SetEnabledAndVisible(true);
                    m_ChoiceViews[i].Show(DialogueMarkup.Parse(m_ChoiceTexts[i], PageContext(), null));
                    await TypeAsync(m_ChoiceViews[i]);
                }

                m_Choices[m_SelectedIndex].Focus();
                m_Selection.SetInputEnabled(true);
            }

            m_LineTyped = m_IsLastPage;
        }

        void IDialogueWindow.FocusChoice(byte index)
        {
            m_SelectedIndex = index;
            m_Choices[index].Focus();
        }

        void IDialogueWindow.SetChoices(ReadOnlySpan<string> choices, byte startingChoice)
        {
            int length = choices.Length;

            m_Choices       = new Label[length];
            m_ChoiceViews   = new DialogueTextView[length];
            m_ChoiceTexts   = choices.ToArray();
            m_SelectedIndex = startingChoice;
            m_Chosen        = NewChosen();

            for (byte i = 0; i < length; i++)
            {
                Label answer = NewAnswer(string.Empty, m_Text);

                byte index = i;

                answer.RegisterCallback<FocusInEvent, byte>(OnChoiceFocused, i);
                answer.SetEnabledAndVisible(false);

                m_UIInstance.Add(answer);
                m_Selection.RegisterChosen(answer, () => Choose(index));
                m_Choices[i]     = answer;
                m_ChoiceViews[i] = new DialogueTextView(answer);
            }

            m_Selection.LinkColumn(m_Choices, true);
        }

        void IDialogueWindow.SetMessageVariables(IReadOnlyList<int> variables)
        {
            m_MessageVariables = variables;
        }

        void IDialogueWindow.SetMessageSpeed(float messageSpeed)
        {
            m_CharactersPerSecond = m_MessageSpeedStore.GetCharactersPerSecond(messageSpeed);
        }

        void IDialogueWindow.SetCharactersPerSecond(float charactersPerSecond)
        {
            m_CharactersPerSecond = charactersPerSecond;
        }

        void IDialogueWindow.SetMessageSkip(MessageSkip skip)
        {
            m_Skip = skip;
        }

        void IDialogueWindow.SetRect(RectInt rect)
        {
            m_Rect = rect;
        }

        void IDialogueWindow.FitToText(Vector2Int position, string message, ReadOnlySpan<string> answers)
        {
            m_FitPosition = position;
            m_FitMessage  = message;
            m_FitAnswers  = answers.ToArray();
        }

        void IDialogueWindow.SetStyle(DialogueWindowStyle style)
        {
            m_Style = style;

            if (m_UIInstance != null)
            {
                ApplyStyle(m_UIInstance);
            }
        }

        void IDialogueWindow.SetNextPageMarkerShown(bool shown)
        {
            ShowNextPageMarker(shown);
        }

        void IDialogueWindow.SetText(DialoguePage dialoguePage, bool isLast)
        {
            m_Page          = dialoguePage;
            m_IsLastPage    = isLast;
            m_PageWords     = new KeptDialogueWords(m_Words);
            m_PageVariables = CopyMessageVariables();

            m_TextView.Show(DialogueMarkup.Parse(dialoguePage, PageContext(), null));
            m_SkipRequested       = false;
            m_SkipToWaitRequested = false;
        }

        bool IDialogueWindow.HasTypedPast(ulong mark)
        {
            if (m_LineTyped || m_TextView.HasPassed(mark))
            {
                return true;
            }

            for (int i = 0; i < m_ChoiceViews.Length; i++)
            {
                if (m_ChoiceViews[i].HasPassed(mark))
                {
                    return true;
                }
            }

            return false;
        }

        void IDialogueWindow.SkipToNextWait()
        {
            m_SkipToWaitRequested = true;
        }

        void IDialogueWindow.SkipToAnimationEnd()
        {
            m_SkipRequested = true;
        }

        // Starting at the end skips the animation, so a window of no seconds opens and closes at once rather than dividing
        // by zero.
        private static float StartProgress(float seconds)
        {
            return seconds > 0f ? 0f : 1f;
        }

        private VisualElement CloneWindow(VisualElement container)
        {
            VisualTreeAsset uiAsset = m_DialogueWindowUIProvider.Get<IDialogueWindow>();

            uiAsset.CloneTree(container, out int index, out _);

            return container[index];
        }

        // Classed as the scope will class it, so the sample measured looks as an answer does.
        private static Label NewAnswer(string text, Label label)
        {
            Label answer = new Label
                           {
                               text = text,
                               style =
                               {
                                   fontSize = label.resolvedStyle.fontSize
                               }
                           };

            answer.AddToClassList(UI_LABEL_CLASS);
            answer.AddToClassList(SelectionScope.SELECTABLE_CLASS);

            return answer;
        }

        // Measures an unseen copy of the window, as measuring a label writes into what it draws from. A label measures
        // nothing until its styles are worked out, the frame after it joins the panel, and an answer's own layout takes
        // a frame more.
        private async Task FitRectToTextAsync()
        {
            VisualElement container = m_UIInstance.parent;
            VisualElement copy      = CloneWindow(container);
            Label         label     = copy.Q<Label>(TEXT);

            copy.AddToClassList(FITTED_CLASS);
            ApplyStyle(copy);
            copy.style.visibility = Visibility.Hidden;

            await Awaitable.NextFrameAsync();

            Label sample = null;

            if (m_FitAnswers.Length > 0)
            {
                sample = NewAnswer(SAMPLE_ANSWER, label);

                copy.Add(sample);

                await Awaitable.NextFrameAsync();
            }

            Vector2 screen = container.layout.size;

            m_Rect = DialogueWindowFit.Rect(m_FitPosition, MeasureMessage(copy, label, sample, screen), screen);

            copy.RemoveFromHierarchy();
        }

        private Vector2 MeasureMessage(VisualElement copy, Label label, Label sample, Vector2 screen)
        {
            IResolvedStyle window = copy.resolvedStyle;
            IResolvedStyle text   = label.resolvedStyle;

            float frameWidth = window.paddingLeft + window.paddingRight + window.borderLeftWidth + window.borderRightWidth +
                               text.marginLeft    + text.marginRight    + text.paddingLeft       + text.paddingRight;

            float frameHeight = window.paddingTop + window.paddingBottom + window.borderTopWidth + window.borderBottomWidth +
                                text.marginTop    + text.marginBottom    + text.paddingTop       + text.paddingBottom;

            float widest = DialogueWindowFit.WidestText(screen.x, frameWidth);

            MeasureAnswers(sample, widest, out float width, out float answersHeight);

            DialogueMarkupContext context = ContextOf(m_Words, m_MessageVariables);
            DialogueBlock         block   = DialogueUtils.ParseIntoPages(m_FitMessage);
            float                 height  = 0f;

            for (int i = 0; i < block.Pages.Length; i++)
            {
                Vector2 size = MeasureText(label, DialogueMarkup.Parse(block.Pages[i], context, null), widest);

                // The answers show under the last page alone.
                float pageHeight = i == block.Pages.Length - 1 ? size.y + answersHeight : size.y;

                width  = math.max(width,  size.x);
                height = math.max(height, pageHeight);
            }

            return new Vector2(width + frameWidth, height + frameHeight);
        }

        private void MeasureAnswers(Label sample, float widest, out float width, out float height)
        {
            width  = 0f;
            height = 0f;

            if (sample == null)
            {
                return;
            }

            DialogueMarkupContext context = ContextOf(m_Words, m_MessageVariables);

            float textStart   = sample.resolvedStyle.borderLeftWidth + sample.resolvedStyle.paddingLeft;
            float rowHeight   = sample.layout.height + sample.resolvedStyle.marginTop + sample.resolvedStyle.marginBottom;
            float lineHeight  = MeasureText(sample, SAMPLE_ANSWER, widest).y;

            for (int i = 0; i < m_FitAnswers.Length; i++)
            {
                Vector2 size = MeasureText(sample, DialogueMarkup.Parse(m_FitAnswers[i], context, null), widest - textStart);

                width   = math.max(width, textStart + size.x);
                height += rowHeight + math.max(0f, size.y - lineHeight);
            }
        }

        private static Vector2 MeasureText(Label label, DialogueText text, float widest)
        {
            label.enableRichText = text.HasIcons;

            return MeasureText(label, text.ToLabelText(), widest);
        }

        // A point more than the text's own width, as one exactly as wide can wrap its last word from rounding.
        private static Vector2 MeasureText(Label label, string text, float widest)
        {
            Vector2 size = label.MeasureTextSize(text, widest, VisualElement.MeasureMode.AtMost, 0f, VisualElement.MeasureMode.Undefined);

            return new Vector2(math.ceil(size.x) + 1f, math.ceil(size.y));
        }

        // The page shown, whose words and numbers stay as they were when it opened, while its buttons follow the player's.
        private DialogueMarkupContext PageContext()
        {
            return ContextOf(m_PageWords, m_PageVariables);
        }

        private DialogueMarkupContext ContextOf(IDialogueWords words, IReadOnlyList<int> variables)
        {
            return new DialogueMarkupContext(variables, m_TextStyles, m_ButtonPrompts, ButtonIcons.On(m_UIInstance.panel), words);
        }

        private int[] CopyMessageVariables()
        {
            int[] variables = new int[m_MessageVariables == null ? 0 : m_MessageVariables.Count];

            for (int i = 0; i < variables.Length; i++)
            {
                variables[i] = m_MessageVariables[i];
            }

            return variables;
        }

        private void ShowNextPageMarker(bool shown)
        {
            if (m_NextPage != null)
            {
                m_NextPage.style.visibility = shown ? Visibility.Visible : Visibility.Hidden;
            }
        }

        private void ApplyStyle(VisualElement window)
        {
            DialogueWindowStyle[] styles = (DialogueWindowStyle[])Enum.GetValues(typeof(DialogueWindowStyle));

            for (int i = 0; i < styles.Length; i++)
            {
                DialogueWindowStyle style = styles[i];

                window.EnableInClassList(StyleClass(style), style == m_Style);
            }
        }

        private static string StyleClass(DialogueWindowStyle style)
        {
            string styleClass = STYLE_CLASS_PREFIX + style.ToString().ToLowerInvariant();

            return styleClass;
        }

        private void Tick(TimerState timerState)
        {
            float deltaTime = timerState.deltaTime / 1000f;

            if (m_ButtonsChanged)
            {
                m_ButtonsChanged = false;

                ShowButtonsAsTheyAre();
            }

            m_TextView.Tick(deltaTime, m_CharactersPerSecond);

            for (int i = 0; i < m_ChoiceViews.Length; i++)
            {
                DialogueTextView choiceView = m_ChoiceViews[i];

                choiceView.Tick(deltaTime, m_CharactersPerSecond);
            }

            if (m_NextPage != null)
            {
                m_NextPage.style.opacity = m_TextView.Blink;
            }
        }

        // One change can be many bindings', so the text is read again once, as the window next ticks.
        private void OnButtonsChanged()
        {
            m_ButtonsChanged = true;
        }

        private void ShowButtonsAsTheyAre()
        {
            if (m_TextView.IsShown)
            {
                m_TextView.Replace(DialogueMarkup.Parse(m_Page, PageContext(), null));
            }

            for (int i = 0; i < m_ChoiceViews.Length; i++)
            {
                if (m_ChoiceViews[i].IsShown)
                {
                    m_ChoiceViews[i].Replace(DialogueMarkup.Parse(m_ChoiceTexts[i], PageContext(), null));
                }
            }
        }

        private void OnSelectionMoved()
        {
            m_OnCursorMoved?.Invoke();
        }

        private void OnChoiceFocused(FocusInEvent evt, byte index)
        {
            m_SelectedIndex = index;
        }

        private void Choose(byte index)
        {
            if (m_Chosen.Task.IsCompleted)
            {
                return;
            }

            m_SelectedIndex = index;
            m_Selection.SetInputEnabled(false);
            m_Chosen.TrySetResult(true);
        }

        private static TaskCompletionSource<bool> NewChosen()
        {
            return new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        }

        private async Task TypeAsync(DialogueTextView view)
        {
            while (view.IsTyping)
            {
                if (m_SkipRequested)
                {
                    view.SkipToEnd();
                    break;
                }

                if (m_SkipToWaitRequested)
                {
                    view.SkipToNextWait();

                    // Spent where a wait stopped it; otherwise it finishes the answers after the text too.
                    m_SkipToWaitRequested = !view.IsTyping;
                    continue;
                }

                await Awaitable.NextFrameAsync();
            }
        }
    }
}
