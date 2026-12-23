using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Dialogue.UI
{
    /// <summary>
    /// Types a <see cref="DialogueText" /> into a <see cref="Label" />: reveals it a character at a time, faster or
    /// slower where it says so, holds at its pauses, and colours and flashes its styled spans.<br /><br />
    /// The label is given the plain text only — rich text is off, but for a page that shows an icon, whose words are kept
    /// from being read as tags — and everything else is applied per glyph by character position as the text is drawn, so
    /// markup can never be shown by mistake and a stray <c>&lt;</c> in a line is just a character.<br /><br />
    /// Driven by <see cref="Tick" /> rather than by frames of its own, so the editor's preview can run it too.
    /// </summary>
    internal sealed class DialogueTextView
    {
        private const float BLINK_SECONDS = 0.8f;
        private const float BLINK_FLOOR   = 0.2f;

        private readonly Label       m_Label;
        private readonly List<ulong> m_Passed;

        private DialogueText m_Text;
        private int          m_Length;
        private float        m_Revealed;
        private int          m_NextPause;
        private int          m_NextMark;
        private float        m_PauseRemaining;
        private float        m_Time;
        private bool         m_Attached;

        public DialogueTextView(Label label)
        {
            m_Label                = label;
            m_Label.enableRichText = false;
            m_Passed               = new List<ulong>();
        }

        // A pause at the end of the text is still typing, so a page counts as typed only once it has run.
        internal bool IsTyping => m_Text != null && (m_Revealed < m_Length || m_PauseRemaining > 0f || m_NextPause < m_Text.Pauses.Count);

        internal bool IsShown => m_Text != null;

#if UNITY_EDITOR
        /// <summary>How many of the page's marks the typing has passed.</summary>
        internal int MarksPassed => m_NextMark;
#endif

        /// <summary>
        /// How strongly what blinks shows now, 1 at its brightest, for what blinks beside the text to keep time with it.
        /// </summary>
        internal float Blink => BLINK_FLOOR + (1f - BLINK_FLOOR) * (0.5f + 0.5f * Mathf.Cos(m_Time * 2f * Mathf.PI / BLINK_SECONDS));

        /// <summary>
        /// Show a page, typed from the start of its text, its speaker's line above it shown at once.
        /// </summary>
        public void Show(DialogueText text)
        {
            m_Text           = text;
            m_Length         = text.Text.Length;
            m_Revealed       = text.TypedFrom;
            m_NextPause      = 0;
            m_NextMark       = 0;
            m_PauseRemaining = 0f;
            m_Time           = 0f;

            PassMarks();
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
            int   length = text.Text.Length;
            float typed  = m_Revealed - m_Text.TypedFrom;

            m_Revealed = m_Revealed < m_Length ? Mathf.Min(text.TypedFrom + typed, length) : length;
            m_Text     = text;
            m_Length   = length;

            WriteLabel();

            m_Label.MarkDirtyRepaint();
        }

        /// <summary>Whether the typing has passed a mark, on this page or on one shown before it.</summary>
        internal bool HasPassed(ulong mark)
        {
            return m_Passed.Contains(mark);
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
                PassMarks();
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

            PassMarks();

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

                m_Revealed       = pause.Index;
                m_PauseRemaining = pause.Seconds;
                m_NextPause++;
            }
            else
            {
                m_Revealed = m_Length;
            }

            PassMarks();

            m_Label.MarkDirtyRepaint();
        }

        private void PassMarks()
        {
            int pausesRun = m_PauseRemaining > 0f ? m_NextPause - 1 : m_NextPause;

            while (m_NextMark < m_Text.Marks.Count)
            {
                DialogueMark mark = m_Text.Marks[m_NextMark];

                if (m_Revealed < mark.Index || pausesRun < mark.PausesBefore)
                {
                    break;
                }

                m_Passed.Add(mark.Id);
                m_NextMark++;
            }
        }

        private void WriteLabel()
        {
            m_Label.enableRichText = m_Text.HasIcons;
            m_Label.text           = m_Text.ToLabelText();
        }

        private void Type(float characters, float deltaTime)
        {
            if (m_PauseRemaining > 0f)
            {
                m_PauseRemaining -= deltaTime;
                return;
            }

            bool pauses = m_NextPause < m_Text.Pauses.Count;
            int  stop   = pauses ? m_Text.Pauses[m_NextPause].Index : m_Length;

            m_Revealed = Reveal(m_Revealed, stop, characters);

            if (pauses && m_Revealed >= stop)
            {
                m_PauseRemaining = m_Text.Pauses[m_NextPause].Seconds;
                m_NextPause++;
            }
        }

        // How far the typing gets, no further than stop, with this many characters to spend at the message's own speed: one
        // typed at twice that costs half of one, and one shown at once nothing.
        private float Reveal(float from, int stop, float characters)
        {
            float revealed = from;

            while (revealed < stop)
            {
                float speed = m_Text.SpeedAt((int)revealed, out int end);
                float to    = Mathf.Min(end, stop);
                float cost  = (to - revealed) / speed;

                if (cost > characters)
                {
                    return Mathf.Min(revealed + characters * speed, to);
                }

                characters -= cost;
                revealed    = to;
            }

            return revealed;
        }

        private void PostProcessTextVertices(TextElement.GlyphsEnumerable glyphs)
        {
            if (m_Text == null)
            {
                return;
            }

            Color shadow = m_Label.resolvedStyle.textShadow.color;
            float blink  = Blink;

            foreach (TextElement.Glyph glyph in glyphs)
            {
                int index = glyph.textRange.start;

                if (index >= m_Revealed)
                {
                    Tint(glyph, null, 0f);
                    glyph.SetTints(Color.clear, Color.clear);
                    continue;
                }

                Color? colour = m_Text.TryGetColour(index, out Color spanColour) ? spanColour : (Color?)null;
                float  alpha  = m_Text.IsBlinking(index) ? blink : 1f;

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
