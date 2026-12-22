using Unity.Collections;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Dialogue.UI
{
    /// <summary>
    /// Types a <see cref="DialogueText" /> into a <see cref="Label" />: reveals it a character at a time, holds at
    /// its pauses, and colours and flashes its styled spans.<br /><br />
    /// The label is given the plain text only — rich text is off, but for a page that shows an icon, whose words are kept
    /// from being read as tags — and everything else is applied per glyph by character position as the text is drawn, so
    /// markup can never be shown by mistake and a stray <c>&lt;</c> in a line is just a character.<br /><br />
    /// Driven by <see cref="Tick" /> rather than by frames of its own, so the editor's preview can run it too.
    /// </summary>
    internal sealed class DialogueTextView
    {
        private const float BLINK_SECONDS = 0.8f;
        private const float BLINK_FLOOR   = 0.2f;

        private readonly Label m_Label;

        private DialogueText m_Text;
        private string       m_Prefix;
        private int          m_Offset;
        private int          m_Length;
        private float        m_Revealed;
        private int          m_NextPause;
        private float        m_PauseRemaining;
        private float        m_Time;
        private bool         m_Attached;

        public DialogueTextView(Label label)
        {
            m_Label                = label;
            m_Label.enableRichText = false;
        }

        // A pause at the end of the text is still typing, so a page counts as typed only once it has run.
        internal bool IsTyping => m_Text != null && (m_Revealed < m_Length || m_PauseRemaining > 0f || m_NextPause < m_Text.Pauses.Count);

        internal bool IsShown => m_Text != null;

        /// <summary>
        /// Show a page, typed from the start. <paramref name="prefix" /> is shown in full and unstyled before it,
        /// such as the speaker's name on its own line.
        /// </summary>
        public void Show(string prefix, DialogueText text)
        {
            m_Text           = text;
            m_Prefix         = prefix;
            m_Offset         = prefix.Length;
            m_Length         = prefix.Length + text.Text.Length;
            m_Revealed       = prefix.Length;
            m_NextPause      = 0;
            m_PauseRemaining = 0f;
            m_Time           = 0f;

            WriteLabel();

            if (!m_Attached)
            {
                m_Label.PostProcessTextVertices += PostProcessTextVertices;
                m_Attached                      =  true;
            }

            m_Label.MarkDirtyRepaint();
        }

        /// <summary>
        /// The page shown, read again now that something it names has changed: the typing carries on from where it was, and
        /// a page typed in full stays so.
        /// </summary>
        public void Replace(DialogueText text)
        {
            int length = m_Offset + text.Text.Length;

            m_Revealed = m_Revealed < m_Length ? Mathf.Min(m_Revealed, length) : length;
            m_Text     = text;
            m_Length   = length;

            WriteLabel();

            m_Label.MarkDirtyRepaint();
        }

        public void Clear()
        {
            if (m_Attached)
            {
                m_Label.PostProcessTextVertices -= PostProcessTextVertices;
                m_Attached                      =  false;
            }

            m_Text       = null;
            m_Label.text = string.Empty;
        }

        /// <summary>
        /// Advance the typing and the blinking. Keep calling after typing ends while blinking text is showing.
        /// </summary>
        public void Tick(float deltaTime, float charactersPerSecond)
        {
            if (m_Text == null)
            {
                return;
            }

            m_Time += deltaTime;

            if (IsTyping)
            {
                Type(deltaTime * charactersPerSecond, deltaTime);
            }

            m_Label.MarkDirtyRepaint();
        }

        /// <summary>
        /// Show the rest at once, skipping any pauses left.
        /// </summary>
        public void SkipToEnd()
        {
            if (m_Text == null)
            {
                return;
            }

            m_Revealed       = m_Length;
            m_NextPause      = m_Text.Pauses.Count;
            m_PauseRemaining = 0f;

            m_Label.MarkDirtyRepaint();
        }

        /// <summary>
        /// Show the text up to the next pause and start it, or the rest where no pause is left. Nothing while a pause
        /// runs.
        /// </summary>
        public void SkipToNextWait()
        {
            if (m_Text == null || m_PauseRemaining > 0f)
            {
                return;
            }

            if (m_NextPause < m_Text.Pauses.Count)
            {
                DialoguePause pause = m_Text.Pauses[m_NextPause];

                m_Revealed       = m_Offset + pause.Index;
                m_PauseRemaining = pause.Seconds;
                m_NextPause++;
            }
            else
            {
                m_Revealed = m_Length;
            }

            m_Label.MarkDirtyRepaint();
        }

        private void WriteLabel()
        {
            m_Label.enableRichText = m_Text.HasIcons;
            m_Label.text           = m_Text.ToLabelText(m_Prefix);
        }

        private void Type(float characters, float deltaTime)
        {
            if (m_PauseRemaining > 0f)
            {
                m_PauseRemaining -= deltaTime;
                return;
            }

            float next = m_Revealed + characters;

            if (m_NextPause < m_Text.Pauses.Count)
            {
                DialoguePause pause   = m_Text.Pauses[m_NextPause];
                int           pauseAt = m_Offset + pause.Index;

                if (next >= pauseAt)
                {
                    next             = pauseAt;
                    m_PauseRemaining = pause.Seconds;
                    m_NextPause++;
                }
            }

            m_Revealed = Mathf.Min(next, m_Length);
        }

        private void PostProcessTextVertices(TextElement.GlyphsEnumerable glyphs)
        {
            if (m_Text == null)
            {
                return;
            }

            Color shadow = m_Label.resolvedStyle.textShadow.color;
            float blink  = BLINK_FLOOR + (1f - BLINK_FLOOR) * (0.5f + 0.5f * Mathf.Cos(m_Time * 2f * Mathf.PI / BLINK_SECONDS));

            foreach (TextElement.Glyph glyph in glyphs)
            {
                int index = glyph.textRange.start;

                if (index >= m_Revealed)
                {
                    Tint(glyph, null, 0f);
                    glyph.SetTints(Color.clear, Color.clear);
                    continue;
                }

                int  textIndex = index - m_Offset;
                bool styled    = textIndex >= 0;

                Color? colour = styled && m_Text.TryGetColour(textIndex, out Color spanColour) ? spanColour : (Color?)null;
                float  alpha  = styled && m_Text.IsBlinking(textIndex) ? blink : 1f;

                if (colour == null && alpha >= 1f)
                {
                    continue;
                }

                Tint(glyph, colour, alpha);

                if (alpha < 1f)
                {
                    glyph.SetTints(null, new Color(shadow.r, shadow.g, shadow.b, shadow.a * alpha));
                }
            }
        }

        private static void Tint(TextElement.Glyph glyph, Color? colour, float alpha)
        {
            NativeSlice<Vertex> vertices = glyph.vertices;

            for (int i = 0; i < vertices.Length; i++)
            {
                Vertex  vertex = vertices[i];
                Color32 tint   = colour.HasValue ? (Color32)colour.Value : vertex.tint;

                tint.a      = (byte)(tint.a * alpha);
                vertex.tint = tint;
                vertices[i] = vertex;
            }
        }
    }
}
