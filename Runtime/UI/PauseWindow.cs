using UnityEngine.UIElements;

namespace RPGFramework.Core.UI
{
    /// <summary>
    /// What a paused module puts in the middle of the screen: a window that stays still, its word blinking inside it,
    /// lit for the seconds it is shown with, then out for as long, from the moment it is shown. The module adds it, shows
    /// it with the text it chose and the game's <see cref="Store.IPauseStore.BlinkSeconds" />, and ticks it on real time
    /// while paused; a game restyles the window through its
    /// <c>rpg-pause</c> class and the word through <c>rpg-pause-word</c>, which Core's shared styles centre, frame and
    /// size.
    /// </summary>
    public sealed class PauseWindow : VisualElement
    {
        private const string USS_CLASS      = "rpg-pause";
        private const string WORD_USS_CLASS = "rpg-pause-word";

        private readonly Label m_Word;

        private float m_BlinkSeconds;
        private float m_SinceBlink;
        private bool  m_Lit;

        public PauseWindow()
        {
            m_Word         = new Label();
            m_BlinkSeconds = 0f;
            m_SinceBlink   = 0f;
            m_Lit          = false;

            name           = "Pause";
            pickingMode    = PickingMode.Ignore;
            style.position = Position.Absolute;
            style.display  = DisplayStyle.None;

            AddToClassList(USS_CLASS);

            m_Word.name        = "Word";
            m_Word.pickingMode = PickingMode.Ignore;

            m_Word.AddToClassList("rpg-ui-label");
            m_Word.AddToClassList(WORD_USS_CLASS);

            Add(m_Word);
        }

        /// <summary>
        /// Shows the window with <paramref name="word" /> lit, its blink starting afresh, lit and then out for
        /// <paramref name="blinkSeconds" /> each, above zero.
        /// </summary>
        public void Show(string word, float blinkSeconds)
        {
            m_Word.text    = word;
            style.display  = DisplayStyle.Flex;
            m_BlinkSeconds = blinkSeconds;
            m_SinceBlink   = 0f;

            SetLit(true);
        }

        public void Hide()
        {
            style.display = DisplayStyle.None;
        }

        /// <summary>Blinks the word by <paramref name="deltaTime" />, in seconds of real time; the window stays.</summary>
        public void Tick(float deltaTime)
        {
            m_SinceBlink += deltaTime;

            bool lit = m_Lit;

            while (m_SinceBlink >= m_BlinkSeconds)
            {
                m_SinceBlink -= m_BlinkSeconds;
                lit = !lit;
            }

            SetLit(lit);
        }

        // Hidden, not removed, so the window keeps the word's size while it is out.
        private void SetLit(bool lit)
        {
            m_Lit                   = lit;
            m_Word.style.visibility = lit ? Visibility.Visible : Visibility.Hidden;
        }
    }
}
