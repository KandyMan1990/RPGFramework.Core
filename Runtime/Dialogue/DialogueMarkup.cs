using System;
using System.Collections.Generic;
using System.Globalization;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace RPGFramework.Core.Dialogue
{
    /// <summary>
    /// Turns a page of dialogue as a writer typed it into the text shown and what happens to it.<br /><br />
    /// Commands sit in curly braces. A command that takes a value is followed by a space and the value; a run
    /// of styled text is opened with the style's name and closed with a slash before it:
    /// <code>
    /// You found a {KeyItem}sword{/KeyItem}!{Wait 1} You have {Var 0} gold.
    /// </code>
    /// <list type="bullet">
    /// <item><c>{Character c}</c> — character c's name, such as <c>{Character Knight}</c>: the player's choice, or their own.</item>
    /// <item><c>{Member n}</c> — the name of whoever is in the party's place n, 0 the leader.</item>
    /// <item><c>{Text k}</c> — the text of key k, such as <c>{Text Items/Potion}</c>.</item>
    /// <item><c>{Var n}</c> — message variable n, 0 to <see cref="MESSAGE_VARIABLE_COUNT" /> - 1, its thousands grouped as
    /// the language groups them; <c>{Var n plain}</c> its digits alone and <c>{Var n hex}</c> in hexadecimal.</item>
    /// <item><c>{Plural n one|other}</c> — the word's form for message variable n, by the language's own rule.</item>
    /// <item><c>{Button a}</c> — the player's button for action a, such as <c>{Button Confirm}</c>: its icon, or its name.</item>
    /// <item><c>{Icon s}</c> — sprite s, from the Sprite Asset the button icons come from.</item>
    /// <item><c>{Name}…{/Name}</c> — a style declared in <see cref="DialogueTextStyles" />.</item>
    /// <item><c>{Colour c}…{/Colour}</c> — a colour, as <c>#RRGGBB</c> or a name such as <c>yellow</c>.</item>
    /// <item><c>{Blink}…{/Blink}</c> — flash the text.</item>
    /// <item><c>{Wait s}</c> — pause the typing for s seconds.</item>
    /// <item><c>{Speed x}…{/Speed}</c> — type the run at x times the message's speed.</item>
    /// <item><c>{Instant}…{/Instant}</c> — show the run at once.</item>
    /// <item><c>{Mark m}</c> — nothing shown: a point called m, such as <c>{Mark Slam}</c>, a script can wait for.</item>
    /// <item><c>{Name a}</c> — a command of the game's own, an <see cref="IDialogueCommand" />.</item>
    /// <item><c>{{</c> — a literal brace.</item>
    /// </list>
    /// The text produced carries no markup of any kind, so a character position in it is a character position on
    /// screen; colour, blinking, icons, speeds, pauses and marks are kept beside it by position. What a command puts in goes in
    /// after the markup is read, so nothing a player typed is ever taken for markup.
    /// </summary>
    [NoAutoStaticsCleanup]
    public static class DialogueMarkup
    {
        public const int MESSAGE_VARIABLE_COUNT = 8;

        internal const string VAR       = "Var";
        internal const string CHARACTER = "Character";
        internal const string MEMBER    = "Member";
        internal const string TEXT      = "Text";
        internal const string PLURAL    = "Plural";
        internal const string BUTTON    = "Button";
        internal const string ICON      = "Icon";
        internal const string COLOUR    = "Colour";
        internal const string BLINK     = "Blink";
        internal const string WAIT      = "Wait";
        internal const string SPEED     = "Speed";
        internal const string INSTANT   = "Instant";
        internal const string MARK      = "Mark";
        internal const string NEW_PAGE  = "NewPage";

        /// <summary>After <see cref="NEW_PAGE" />: the page is turned without the marker that says there is more.</summary>
        internal const string UNMARKED = "Unmarked";

#if UNITY_EDITOR
        private static readonly string[] m_Commands = { VAR, CHARACTER, MEMBER, TEXT, PLURAL, BUTTON, ICON, COLOUR, BLINK, WAIT, SPEED, INSTANT, MARK, NEW_PAGE };

#endif
        private static readonly Dictionary<string, Color> m_ColourNames = new Dictionary<string, Color>(StringComparer.OrdinalIgnoreCase)
                                                                          {
                                                                              { "white", Color.white },
                                                                              { "black", Color.black },
                                                                              { "grey", Color.grey },
                                                                              { "gray", Color.grey },
                                                                              { "red", Color.red },
                                                                              { "green", new Color(0f, 0.5f, 0f) },
                                                                              { "lime", Color.green },
                                                                              { "blue", Color.blue },
                                                                              { "yellow", new Color(1f, 0.92f, 0.016f) },
                                                                              { "cyan", Color.cyan },
                                                                              { "magenta", Color.magenta },
                                                                              { "orange", new Color(1f,   0.647f, 0f) },
                                                                              { "purple", new Color(0.5f, 0f,     0.5f) }
                                                                          };

        /// <summary>A page as a window shows it: its speaker on a line of their own, if it has one, then its text.</summary>
        /// <param name="problems">Collects a readable line per mistake. Null to ignore them.</param>
        internal static DialogueText Parse(DialoguePage page, DialogueMarkupContext context, List<string> problems)
        {
            DialogueMarkupReader reader = new DialogueMarkupReader(context, problems);

            reader.ReadSpeaker(page.SpeakerId);
            reader.Read(page.Text);

            return reader.ToText();
        }

        /// <summary>Text with no speaker, such as an answer.</summary>
        /// <param name="problems">Collects a readable line per mistake. Null to ignore them.</param>
        internal static DialogueText Parse(string source, DialogueMarkupContext context, List<string> problems)
        {
            DialogueMarkupReader reader = new DialogueMarkupReader(context, problems);

            reader.Read(source);

            return reader.ToText();
        }

#if UNITY_EDITOR
        /// <summary>
        /// Parse only to find mistakes, as the editor does when text arrives from a sheet.
        /// </summary>
        internal static string[] Validate(string source, DialogueMarkupContext context)
        {
            List<string>   problems = new List<string>();
            List<string>   marks    = new List<string>();
            DialoguePage[] pages    = DialogueUtils.ParseIntoPages(source).Pages;

            for (int i = 0; i < pages.Length; i++)
            {
                DialoguePage page = pages[i];

                if (i < pages.Length - 1 && page.SpeakerId.Length == 0 && page.Text.StartsWith("["))
                {
                    problems.Add($"{{{NEW_PAGE}}} comes before the ']' that ends a speaker's name, so the page has no speaker");
                }

                AddMarks(Parse(page, context, problems), marks, problems);
            }

            return problems.ToArray();
        }

        /// <summary>The names of a line's marks, on any of its pages, in the order they are typed.</summary>
        internal static string[] MarksIn(string source, DialogueMarkupContext context)
        {
            List<string>   marks = new List<string>();
            DialoguePage[] pages = DialogueUtils.ParseIntoPages(source).Pages;

            for (int i = 0; i < pages.Length; i++)
            {
                AddMarks(Parse(pages[i], context, null), marks, null);
            }

            return marks.ToArray();
        }

        private static void AddMarks(DialogueText text, List<string> marks, List<string> problems)
        {
            for (int i = 0; i < text.Marks.Count; i++)
            {
                string mark = text.Marks[i].Name;

                if (marks.Contains(mark))
                {
                    problems?.Add($"{{{MARK} {mark}}} is in the line more than once, and a script waiting for it carries on at the first: give each a name of its own");
                }
                else
                {
                    marks.Add(mark);
                }
            }
        }

        /// <summary>Whether the framework reads this name as a command of its own.</summary>
        internal static bool IsCommand(string name)
        {
            return Array.IndexOf(m_Commands, name) >= 0;
        }

        /// <summary>
        /// A line split into its pages, each with its speaker taken off the front, as a window shows them.
        /// </summary>
        internal static IReadOnlyList<DialoguePage> ToPages(string source)
        {
            IReadOnlyList<DialoguePage> pages = DialogueUtils.ParseIntoPages(source).Pages;

            return pages;
        }
#endif

        internal static bool TryParseColour(string value, out Color colour)
        {
            if (m_ColourNames.TryGetValue(value, out colour))
            {
                return true;
            }

            string hex = value.StartsWith("#") ? value.Substring(1) : string.Empty;

            if ((hex.Length != 6 && hex.Length != 8) || !uint.TryParse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint packed))
            {
                colour = default;
                return false;
            }

            if (hex.Length == 6)
            {
                packed = (packed << 8) | 0xFF;
            }

            colour = new Color32((byte)(packed >> 24), (byte)(packed >> 16), (byte)(packed >> 8), (byte)packed);

            return true;
        }
    }
}
