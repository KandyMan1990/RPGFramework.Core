using System.Collections.Generic;
using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Dialogue.UI;
using RPGFramework.Core.Input;
using RPGFramework.Core.PlayerLoop;
using Unity.Properties;
using UnityEngine.UIElements;

namespace RPGFramework.Core.UI
{
    /// <summary>
    /// A label whose text is written in dialogue's markup, for a menu's help or its longer texts: a button by the player's
    /// own control, an icon, a colour, a word or a number of the game's, all of it shown at once. The typing's commands do
    /// nothing in it. It shows its text as written until <see cref="IMarkupService" /> has it read it, as a menu does for
    /// every one in its layout. A localised text's binding writes its <c>markup</c>.
    /// </summary>
    [UxmlElement]
    public sealed partial class MarkupLabel : Label
    {
        private readonly DialogueTextView           m_View;
        private readonly IVisualElementScheduledItem m_Ticker;

        private IDialogueTextStyles  m_Styles;
        private IButtonPromptService m_Buttons;
        private IDialogueWords       m_Words;
        private IDialogueWords       m_KeptWords;
        private IReadOnlyList<long?> m_Amounts;
        private string               m_Name;
        private string               m_Markup;
        private DialogueText         m_Text;
        private bool                 m_IsListening;
        private bool                 m_ButtonsChanged;

        /// <summary>Its text as written, commands and all, with no numbers for <c>{Amount}</c> and no one for <c>{Name}</c>.</summary>
        [UxmlAttribute, CreateProperty]
        public string markup
        {
            get => m_Markup;
            set => Show(value, null, null);
        }

        public MarkupLabel()
        {
            m_View   = new DialogueTextView(this);
            m_Markup = string.Empty;
            m_Ticker = schedule.Execute(Tick).Every(0);

            m_Ticker.Pause();

            RegisterCallback<AttachToPanelEvent>(_ => OnAttachedToPanel());
            RegisterCallback<DetachFromPanelEvent>(_ => StopListening());
        }

        /// <summary>Shows a description of something with an effect, an item or a spell.</summary>
        /// <param name="description">Its text as written.</param>
        /// <param name="firstArgument">The first number its effect is given, which <c>{Amount}</c> shows.</param>
        /// <param name="secondArgument">The second, which <c>{Amount 2}</c> shows.</param>
        public void ShowDescription(string description, long firstArgument, long secondArgument)
        {
            Show(description, new long?[] { firstArgument, secondArgument }, null);
        }

        /// <summary>Shows what came of something: an item used, a spell cast.</summary>
        /// <param name="notice">Its text as written.</param>
        /// <param name="name">Whom it was used on, for <c>{Name}</c>; null for no one, or everyone.</param>
        /// <param name="firstAmount">The number <c>{Amount}</c> shows.</param>
        /// <param name="secondAmount">The number <c>{Amount 2}</c> shows.</param>
        public void ShowNotice(string notice, string name, long firstAmount, long secondAmount)
        {
            Show(notice, new long?[] { firstAmount, secondAmount }, name);
        }

        /// <summary>Has it read its text from now on, the text it holds included.</summary>
        internal void Read(IDialogueTextStyles styles, IButtonPromptService buttons, IDialogueWords words)
        {
            StopListening();

            m_Styles  = styles;
            m_Buttons = buttons;
            m_Words   = words;

            if (panel != null)
            {
                StartListening();
            }

            Show(m_Markup, m_Amounts, m_Name);
        }

        private void Show(string source, IReadOnlyList<long?> amounts, string name)
        {
            m_Markup  = source ?? string.Empty;
            m_Amounts = amounts;
            m_Name    = name;

            if (m_Words == null)
            {
                text = m_Markup;

                return;
            }

            m_KeptWords      = new KeptDialogueWords(m_Words);
            m_Text           = Parse();
            m_ButtonsChanged = false;

            m_View.Show(m_Text);
            m_View.SkipToEnd();
            TickWhileItBlinks();
        }

        private DialogueText Parse()
        {
            return DialogueMarkup.Parse(m_Markup, DialogueMarkupContext.InAMenu(m_Amounts, m_Name, m_Styles, m_Buttons, ButtonIcons.On(panel), m_KeptWords), null);
        }

        // Its buttons may have changed while it was on no panel, and which icons there are is the panel's to say.
        private void OnAttachedToPanel()
        {
            if (m_Words != null)
            {
                StartListening();
                ReadAgain();
            }
        }

        private void StartListening()
        {
            m_Buttons.OnChanged += OnButtonsChanged;
            m_IsListening       =  true;
        }

        private void StopListening()
        {
            if (m_IsListening)
            {
                m_Buttons.OnChanged -= OnButtonsChanged;
                m_IsListening       =  false;
            }
        }

        // One change can be many bindings', so the text is read again once, as the panel next updates.
        private void OnButtonsChanged()
        {
            m_ButtonsChanged = true;
            m_Ticker.Resume();
        }

        private void Tick()
        {
            if (m_ButtonsChanged)
            {
                ReadAgain();
            }

            m_View.Tick(FrameTime.Unscaled, 0f);
            TickWhileItBlinks();
        }

        private void ReadAgain()
        {
            m_ButtonsChanged = false;
            m_Text           = Parse();

            m_View.Replace(m_Text);
            TickWhileItBlinks();
        }

        private void TickWhileItBlinks()
        {
            if (m_Text.Blinks)
            {
                m_Ticker.Resume();
            }
            else
            {
                m_Ticker.Pause();
            }
        }
    }
}
