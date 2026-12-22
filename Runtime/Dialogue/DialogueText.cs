using System.Collections.Generic;
using System.Text;
using RPGFramework.Core.Input;
using UnityEngine;

namespace RPGFramework.Core.Dialogue
{
    /// <summary>
    /// A page of dialogue with its markup resolved: the characters shown, and by character position, what colour
    /// they are, which blink, which is an icon, and where the typing pauses. See <see cref="DialogueMarkup" />.
    /// </summary>
    internal sealed class DialogueText
    {
        /// <summary>The character an icon takes the place of, as Unity's text counts a sprite as one.</summary>
        internal const char ICON = '\uFFFC';

        private const string AS_WRITTEN     = "<noparse>";
        private const string AS_WRITTEN_END = "</noparse>";

        public  string                          Text   { get; }
        public  IReadOnlyList<DialoguePause>    Pauses { get; }
        private IReadOnlyList<DialogueTextSpan> Spans  { get; }
        private IReadOnlyList<DialogueIcon>     Icons  { get; }

        /// <summary>Whether a label needs rich text to show it, as drawing an icon does.</summary>
        internal bool HasIcons => Icons.Count > 0;

        internal DialogueText(string text, IReadOnlyList<DialoguePause> pauses, IReadOnlyList<DialogueTextSpan> spans, IReadOnlyList<DialogueIcon> icons)
        {
            Text   = text;
            Pauses = pauses;
            Spans  = spans;
            Icons  = icons;
        }

        /// <summary>
        /// What a label is given to show it after <paramref name="prefix" />: the text itself, or, where it
        /// <see cref="HasIcons" />, rich text whose only tags are the icons', what was written kept from being read as any.
        /// </summary>
        internal string ToLabelText(string prefix)
        {
            if (!HasIcons)
            {
                return prefix + Text;
            }

            StringBuilder label = new StringBuilder(AS_WRITTEN).Append(prefix);
            int           next  = 0;

            for (int i = 0; i < Icons.Count; i++)
            {
                DialogueIcon icon = Icons[i];

                label.Append(Text, next, icon.Index - next).Append(AS_WRITTEN_END).Append(ButtonIcons.Tag(icon.Name)).Append(AS_WRITTEN);
                next = icon.Index + 1;
            }

            return label.Append(Text, next, Text.Length - next).Append(AS_WRITTEN_END).ToString();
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

                if (span.Colour.HasValue && span.Contains(index) && span.Start >= innermost)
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
    }

    /// <summary>
    /// Characters <see cref="Start" /> up to, but not including, <see cref="End" />.
    /// </summary>
    internal readonly struct DialogueTextSpan
    {
        public readonly int    Start;
        public readonly int    End;
        public readonly Color? Colour;
        public readonly bool   Blink;

        public DialogueTextSpan(int start, int end, Color? colour, bool blink)
        {
            Start  = start;
            End    = end;
            Colour = colour;
            Blink  = blink;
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
