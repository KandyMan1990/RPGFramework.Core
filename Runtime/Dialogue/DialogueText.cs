using System.Collections.Generic;
using System.Text;
using RPGFramework.Core.Input;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Core.Dialogue
{
    /// <summary>
    /// A page of dialogue with its markup resolved: the characters shown, and by character position, what colour
    /// they are, which blink, which is an icon, how fast they type, where the typing pauses and where a script may be
    /// waiting for it to get to. See <see cref="DialogueMarkup" />.
    /// </summary>
    internal sealed class DialogueText
    {
        /// <summary>The character an icon takes the place of, as Unity's text counts a sprite as one.</summary>
        internal const char ICON = '\uFFFC';

        private const char TAG = '<';

        private const string AS_WRITTEN     = "<noparse>";
        private const string AS_WRITTEN_END = "</noparse>";

        /// <summary>Every character shown, the speaker's line first where there is one.</summary>
        public string Text { get; }

        /// <summary>Where the typing starts, everything before it, the speaker's line, being shown whole.</summary>
        internal int TypedFrom { get; }

        public  IReadOnlyList<DialoguePause>    Pauses { get; }
        internal IReadOnlyList<DialogueMark>    Marks  { get; }
        private IReadOnlyList<DialogueTextSpan> Spans  { get; }
        private IReadOnlyList<DialogueIcon>     Icons  { get; }

        /// <summary>Whether a label needs rich text to show it, as drawing an icon does.</summary>
        internal bool HasIcons => Icons.Count > 0;

        /// <summary>Whether any of it flashes, so what shows it has to keep it ticking.</summary>
        internal bool Blinks { get; }

        internal DialogueText(string text, int typedFrom, IReadOnlyList<DialoguePause> pauses, IReadOnlyList<DialogueMark> marks, IReadOnlyList<DialogueTextSpan> spans, IReadOnlyList<DialogueIcon> icons)
        {
            Text      = text;
            TypedFrom = typedFrom;
            Pauses    = pauses;
            Marks     = marks;
            Spans     = spans;
            Icons     = icons;
            Blinks    = HasBlink(spans);
        }

        /// <summary>
        /// What a label is given to show it: the text itself, or, where it <see cref="HasIcons" />, rich text whose only
        /// tags are the icons', what was written kept from being read as any.
        /// </summary>
        internal string ToLabelText()
        {
            if (!HasIcons)
            {
                return Text;
            }

            StringBuilder label = new StringBuilder(AS_WRITTEN);
            int           next  = 0;

            for (int i = 0; i < Icons.Count; i++)
            {
                DialogueIcon icon = Icons[i];

                AppendAsWritten(label, next, icon.Index);
                label.Append(AS_WRITTEN_END).Append(ButtonIcons.Tag(icon.Name)).Append(AS_WRITTEN);
                next = icon.Index + 1;
            }

            AppendAsWritten(label, next, Text.Length);

            return label.Append(AS_WRITTEN_END).ToString();
        }

        /// <summary>
        /// How many times the message's speed a character types at, <see cref="DialogueTextSpan.INSTANT" /> for one shown
        /// at once, and <paramref name="end" />, where that may next change.
        /// </summary>
        internal float SpeedAt(int index, out int end)
        {
            float speed     = 1f;
            int   innermost = -1;

            end = Text.Length;

            for (int i = 0; i < Spans.Count; i++)
            {
                DialogueTextSpan span = Spans[i];

                if (span.Speed == DialogueTextSpan.NO_SPEED)
                {
                    continue;
                }

                if (span.Contains(index))
                {
                    end = Mathf.Min(end, span.End);

                    if (span.Start > innermost)
                    {
                        innermost = span.Start;
                        speed     = span.Speed;
                    }
                }
                else if (span.Start > index)
                {
                    end = Mathf.Min(end, span.Start);
                }
            }

            return speed;
        }

        /// <summary>
        /// The colour of the innermost coloured span covering a character, if any.
        /// </summary>
        public bool TryGetColour(int index, out Color colour)
        {
            int innermost = -1;

            colour = default;

            for (int i = 0; i < Spans.Count; i++)
            {
                DialogueTextSpan span = Spans[i];

                // Of two that start together, the first is the inner, as it closed first.
                if (span.Colour.HasValue && span.Contains(index) && span.Start > innermost)
                {
                    innermost = span.Start;
                    colour    = span.Colour.Value;
                }
            }

            bool found = innermost >= 0;

            return found;
        }

        public bool IsBlinking(int index)
        {
            for (int i = 0; i < Spans.Count; i++)
            {
                DialogueTextSpan span = Spans[i];

                if (span.Blink && span.Contains(index))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool HasBlink(IReadOnlyList<DialogueTextSpan> spans)
        {
            for (int i = 0; i < spans.Count; i++)
            {
                if (spans[i].Blink)
                {
                    return true;
                }
            }

            return false;
        }

        // A player's own name can hold the tag that ends this, so each '<' is cut off from what follows it.
        private void AppendAsWritten(StringBuilder label, int start, int end)
        {
            for (int i = start; i < end; i++)
            {
                label.Append(Text[i]);

                if (Text[i] == TAG)
                {
                    label.Append(AS_WRITTEN_END).Append(AS_WRITTEN);
                }
            }
        }
    }

    /// <summary>
    /// Characters <see cref="Start" /> up to, but not including, <see cref="End" />.
    /// </summary>
    internal readonly struct DialogueTextSpan
    {
        /// <summary>A <see cref="Speed" /> for a span that says nothing of the typing.</summary>
        internal const float NO_SPEED = 0f;

        /// <summary>A <see cref="Speed" /> for a span shown at once.</summary>
        internal const float INSTANT = float.PositiveInfinity;

        public readonly int    Start;
        public readonly int    End;
        public readonly Color? Colour;
        public readonly bool   Blink;
        public readonly float  Speed;

        public DialogueTextSpan(int start, int end, Color? colour, bool blink, float speed)
        {
            Start  = start;
            End    = end;
            Colour = colour;
            Blink  = blink;
            Speed  = speed;
        }

        public bool Contains(int index)
        {
            bool contains = index >= Start && index < End;

            return contains;
        }
    }

    /// <summary>
    /// The character at <see cref="Index" /> is the sprite called <see cref="Name" />.
    /// </summary>
    internal readonly struct DialogueIcon
    {
        public readonly int    Index;
        public readonly string Name;

        public DialogueIcon(int index, string name)
        {
            Index = index;
            Name  = name;
        }
    }

    /// <summary>
    /// A point the typing passes once <see cref="Index" /> characters are showing and <see cref="PausesBefore" /> of the
    /// page's pauses have run, as a mark can share its place with one written before it and one after.
    /// </summary>
    internal readonly struct DialogueMark
    {
        public readonly int   Index;
        public readonly int   PausesBefore;
        public readonly ulong Id;

#if UNITY_EDITOR
        internal readonly string Name;
#endif

        public DialogueMark(int index, int pausesBefore, string name)
        {
            Index        = index;
            PausesBefore = pausesBefore;
            Id           = Fnv1a64.Hash(name);

#if UNITY_EDITOR
            Name = name;
#endif
        }
    }

    /// <summary>
    /// Typing stops for <see cref="Seconds" /> once <see cref="Index" /> characters are showing.
    /// </summary>
    internal readonly struct DialoguePause
    {
        public readonly int   Index;
        public readonly float Seconds;

        public DialoguePause(int index, float seconds)
        {
            Index   = index;
            Seconds = seconds;
        }
    }
}
