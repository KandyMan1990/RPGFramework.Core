using System.Collections.Generic;
using System.Globalization;
using System.Text;
using RPGFramework.Core.Input;
using UnityEngine;

namespace RPGFramework.Core.Dialogue
{
    /// <summary>
    /// One reading of a page, its speaker and then its text, or of a menu's text, gathered into a <see cref="DialogueText" />. See
    /// <see cref="DialogueMarkup" /> for what it reads.
    /// </summary>
    internal sealed class DialogueMarkupReader
    {
        private const string GROUPED     = "#,0";
        private const string HEXADECIMAL = "X";

        private const string PLAIN = "plain";
        private const string HEX   = "hex";

        private const string SECOND = "2";

        private const char FORM_SEPARATOR = '|';
        private const char KEY_SEPARATOR  = '/';

        private readonly DialogueMarkupContext  m_Context;
        private readonly List<string>           m_Problems;
        private readonly StringBuilder          m_Text;
        private readonly List<DialogueTextSpan> m_Spans;
        private readonly List<DialoguePause>    m_Pauses;
        private readonly List<DialogueMark>     m_Marks;
        private readonly List<DialogueIcon>     m_Icons;
        private readonly Stack<OpenSpan>        m_Open;

        private int  m_TypedFrom;
        private bool m_InSpeaker;

        /// <param name="problems">Collects a readable line per mistake. Null to ignore them.</param>
        internal DialogueMarkupReader(DialogueMarkupContext context, List<string> problems)
        {
            m_Context   = context;
            m_Problems  = problems;
            m_Text      = new StringBuilder();
            m_Spans     = new List<DialogueTextSpan>();
            m_Pauses    = new List<DialoguePause>();
            m_Marks     = new List<DialogueMark>();
            m_Icons     = new List<DialogueIcon>();
            m_Open      = new Stack<OpenSpan>();
            m_TypedFrom = 0;
            m_InSpeaker = false;
        }

        /// <summary>
        /// Reads who speaks, shown whole on a line of its own above the text, which comes after. One who comes to nothing,
        /// as an empty place in the party does, has no line.
        /// </summary>
        internal void ReadSpeaker(string source)
        {
            m_InSpeaker = true;

            Read(source);

            m_InSpeaker = false;

            if (IsBlank())
            {
                m_Text.Clear();
                m_Spans.Clear();
            }
            else
            {
                // Not a platform's line ending, so the positions the styling is keyed to are the same everywhere.
                m_Text.Append('\n');
            }

            m_TypedFrom = m_Text.Length;
        }

        internal void Read(string source)
        {
            int i = 0;

            while (i < source.Length)
            {
                char c = source[i];

                if (c != '{')
                {
                    m_Text.Append(c);
                    i++;
                    continue;
                }

                if (i + 1 < source.Length && source[i + 1] == '{')
                {
                    m_Text.Append('{');
                    i += 2;
                    continue;
                }

                int close = source.IndexOf('}', i + 1);

                if (close < 0)
                {
                    m_Problems?.Add($"'{{' at character {i} is never closed with '}}'. Write {{{{ for a literal brace");
                    m_Text.Append(source, i, source.Length - i);
                    break;
                }

                string command = source.Substring(i + 1, close - i - 1).Trim();
                i = close + 1;

                if (command.StartsWith("/"))
                {
                    Close(command.Substring(1).Trim());
                    continue;
                }

                SplitFirst(command, out string name, out string argument);
                ReadCommand(name, argument);
            }

            while (m_Open.Count > 0)
            {
                OpenSpan span = m_Open.Pop();

                m_Problems?.Add($"{{{span.Name}}} is never closed with {{/{span.Name}}}");
                AddSpan(span);
            }
        }

        internal DialogueText ToText()
        {
            return new DialogueText(m_Text.ToString(), m_TypedFrom, m_Pauses.ToArray(), m_Marks.ToArray(), m_Spans.ToArray(), m_Icons.ToArray());
        }

        private void ReadCommand(string name, string argument)
        {
#if UNITY_EDITOR
            CheckNameIsOnlyOneThing(name);
#endif

            switch (name)
            {
                case DialogueMarkup.VAR:
                    ReadVariable(argument);
                    break;

                case DialogueMarkup.AMOUNT:
                    ReadAmount(argument);
                    break;

                case DialogueMarkup.NAME:
                    ReadName(argument);
                    break;

                case DialogueMarkup.CHARACTER:
                    ReadCharacter(argument);
                    break;

                case DialogueMarkup.MEMBER:
                    ReadMember(argument);
                    break;

                case DialogueMarkup.TEXT:
                    ReadText(argument);
                    break;

                case DialogueMarkup.PLURAL:
                    ReadPlural(argument);
                    break;

                case DialogueMarkup.BUTTON:
                    ReadButton(argument);
                    break;

                case DialogueMarkup.ICON:
                    ReadIcon(argument);
                    break;

                case DialogueMarkup.COLOUR:
                    ReadColour(argument);
                    break;

                case DialogueMarkup.BLINK:
                    m_Open.Push(new OpenSpan(DialogueMarkup.BLINK, m_Text.Length, null, true, DialogueTextSpan.NO_SPEED));
                    break;

                case DialogueMarkup.WAIT:
                    ReadWait(argument);
                    break;

                case DialogueMarkup.SPEED:
                    ReadSpeed(argument);
                    break;

                case DialogueMarkup.INSTANT:
                    OpenTyping(DialogueMarkup.INSTANT, DialogueTextSpan.INSTANT);
                    break;

                case DialogueMarkup.MARK:
                    ReadMark(argument);
                    break;

                case DialogueMarkup.NEW_PAGE:
                    m_Problems?.Add(m_Context.InMenu
                                        ? $"{{{DialogueMarkup.NEW_PAGE}}} does nothing in a menu, whose text has no pages"
                                        : $"{{{DialogueMarkup.NEW_PAGE} {argument}}} takes nothing after it but {DialogueMarkup.UNMARKED}, for a page turned without the marker");
                    break;

                default:
                    ReadNamed(name, argument);
                    break;
            }
        }

        private void ReadVariable(string argument)
        {
            SplitFirst(argument, out string variable, out string form);

            if (TryReadVariable(variable, out long value))
            {
                AddNumber(value, form, DialogueMarkup.VAR, argument);
            }
            else if (m_Context.InMenu)
            {
                m_Problems?.Add($"{{{DialogueMarkup.VAR} {argument}}} needs a whole number of the Variable Map, by the name the map lists it by, such as {{{DialogueMarkup.VAR} Money}}: a menu has no message variables, and a Float, a ULong, which holds a hash, and anything in Temp cannot be shown");
            }
            else
            {
                m_Problems?.Add($"{{{DialogueMarkup.VAR} {argument}}} needs a slot from 0 to {DialogueMarkup.MESSAGE_VARIABLE_COUNT - 1}, such as {{{DialogueMarkup.VAR} 0}}, or a whole number of the Variable Map, by the name the map lists it by, such as {{{DialogueMarkup.VAR} Money}}: a Float, a ULong, which holds a hash, and anything in Temp cannot be shown");
            }
        }

        private void ReadAmount(string argument)
        {
            SplitAmount(argument, out int place, out string form);

            if (TryReadAmount(place, out long value))
            {
                AddNumber(value, form, DialogueMarkup.AMOUNT, argument);
            }
            else
            {
                m_Problems?.Add($"{Written(DialogueMarkup.AMOUNT, argument)} has no number here: only an item's or a spell's description and what using it says have one, where its effect is given a number there, and a script's notice, one");
            }
        }

        private void ReadName(string argument)
        {
            if (argument.Length > 0)
            {
                m_Problems?.Add($"{Written(DialogueMarkup.NAME, argument)} takes nothing after it: {{{DialogueMarkup.CHARACTER} {argument}}} is a character by name");
            }
            else if (m_Context.Name == null)
            {
                m_Problems?.Add($"{Written(DialogueMarkup.NAME, argument)} has no name here: only what using an item or casting a spell on one member says has one, that member's, and a script's notice given one");
            }
            else
            {
                m_Text.Append(m_Context.Name);
            }
        }

        /// <param name="command">The command showing it, and <paramref name="argument" /> what is written after it, for a problem to name.</param>
        private void AddNumber(long value, string form, string command, string argument)
        {
            switch (form)
            {
                case PLAIN:
                    m_Text.Append(value.ToString(CultureInfo.InvariantCulture));
                    break;

                case HEX:
                    // A negative number that fits 32 bits is written in 32.
                    m_Text.Append((value < 0 && value >= int.MinValue ? (uint)value : value).ToString(HEXADECIMAL, CultureInfo.InvariantCulture));
                    break;

                default:
                    if (form.Length > 0)
                    {
                        m_Problems?.Add($"{Written(command, argument)} shows a number as {PLAIN} or {HEX}, or grouped with nothing after it, not as '{form}'");
                    }

                    m_Text.Append(value.ToString(GROUPED, CultureInfo.GetCultureInfo(m_Context.Words.Language)));
                    break;
            }
        }

        private void ReadCharacter(string argument)
        {
            if (m_Context.Words.TryGetCharacter(argument, out string name))
            {
                m_Text.Append(name);
            }
            else
            {
                m_Problems?.Add($"{{{DialogueMarkup.CHARACTER} {argument}}} needs a character the Character Database has and gives a name, written as the database writes it");
            }
        }

        private void ReadMember(string argument)
        {
            if (int.TryParse(argument, NumberStyles.None, CultureInfo.InvariantCulture, out int slot) && m_Context.Words.TryGetMember(slot, out string name))
            {
                m_Text.Append(name);
            }
            else
            {
                m_Problems?.Add($"{{{DialogueMarkup.MEMBER} {argument}}} needs one of the party's places, {{{DialogueMarkup.MEMBER} 0}} the leader");
            }
        }

        private void ReadText(string argument)
        {
            if (argument.IndexOf(KEY_SEPARATOR) <= 0)
            {
                m_Problems?.Add($"{{{DialogueMarkup.TEXT} {argument}}} needs a sheet and a key, such as {{{DialogueMarkup.TEXT} Items/Potion}}");
            }
            else if (m_Context.Words.TryGetText(argument, out string text))
            {
                m_Text.Append(text);
            }
            else
            {
                m_Problems?.Add($"{{{DialogueMarkup.TEXT} {argument}}} names a key no sheet has");
            }
        }

        private void ReadPlural(string argument)
        {
            SplitFirst(argument, out string number, out string written);

            if (!TryReadNumber(number, ref written, out long value) || written.Length == 0)
            {
                m_Problems?.Add($"{{{DialogueMarkup.PLURAL} {argument}}} needs a number {{{DialogueMarkup.VAR}}} could show here, or {DialogueMarkup.AMOUNT}, and a word's forms, such as {{{DialogueMarkup.PLURAL} Money coin{FORM_SEPARATOR}coins}}");
                return;
            }

            string   language = m_Context.Words.Language;
            string[] forms    = written.Split(FORM_SEPARATOR);

#if UNITY_EDITOR
            CheckForms(argument, forms.Length, language);
#endif

            m_Text.Append(forms[Mathf.Min(PluralForms.FormOf(language, value), forms.Length - 1)].Trim());
        }

        private void ReadButton(string argument)
        {
            IButtonNames buttons = m_Context.Buttons;

            if (buttons != null && buttons.TryGetIcon(argument, m_Context.Icons, out string icon))
            {
                AddIcon(icon);
            }
            else if (buttons != null && buttons.TryGetName(argument, out string name))
            {
                m_Text.Append(name);
            }
            else
            {
                m_Problems?.Add($"{{{DialogueMarkup.BUTTON} {argument}}} needs an action the project's input actions have, such as {{{DialogueMarkup.BUTTON} Confirm}}, or one and its direction, such as {{{DialogueMarkup.BUTTON} Movement up}}");
            }
        }

        // One with no sprite shows its name, as a button does.
        private void ReadIcon(string argument)
        {
            if (ButtonIcons.TryFind(m_Context.Icons, argument, out string icon))
            {
                AddIcon(icon);
            }
            else
            {
                m_Problems?.Add($"{{{DialogueMarkup.ICON} {argument}}} needs a sprite of that name in the Sprite Asset the button icons come from");
                m_Text.Append(argument);
            }
        }

        private void ReadColour(string argument)
        {
            Color? colour = null;

            if (DialogueMarkup.TryParseColour(argument, out Color parsed))
            {
                colour = parsed;
            }
            else
            {
                m_Problems?.Add($"{{{DialogueMarkup.COLOUR} {argument}}} needs a colour, such as {{{DialogueMarkup.COLOUR} #2CE2DD}} or {{{DialogueMarkup.COLOUR} yellow}}");
            }

            m_Open.Push(new OpenSpan(DialogueMarkup.COLOUR, m_Text.Length, colour, false, DialogueTextSpan.NO_SPEED));
        }

        private void ReadWait(string argument)
        {
            if (!TryParseNumber(argument, out float seconds) || seconds < 0f)
            {
                m_Problems?.Add($"{{{DialogueMarkup.WAIT} {argument}}} needs a number of seconds, such as {{{DialogueMarkup.WAIT} 1}} or {{{DialogueMarkup.WAIT} 0.5}}");
            }
            else if (IsTyped(DialogueMarkup.WAIT))
            {
                m_Pauses.Add(new DialoguePause(m_Text.Length, seconds));
            }
        }

        private void ReadSpeed(string argument)
        {
            bool isSpeed = TryParseNumber(argument, out float speed) && speed > 0f;

            if (!isSpeed)
            {
                m_Problems?.Add($"{{{DialogueMarkup.SPEED} {argument}}} needs how many times the message's speed, more than 0, such as {{{DialogueMarkup.SPEED} 0.5}} for half of it");
            }

            OpenTyping(DialogueMarkup.SPEED, isSpeed ? speed : DialogueTextSpan.NO_SPEED);
        }

        private void ReadMark(string argument)
        {
            if (argument.Length == 0)
            {
                m_Problems?.Add($"{{{DialogueMarkup.MARK}}} needs a name for a script to wait for, such as {{{DialogueMarkup.MARK} Slam}}");
            }
            else if (IsTyped(DialogueMarkup.MARK))
            {
                m_Marks.Add(new DialogueMark(m_Text.Length, m_Pauses.Count, argument));
            }
        }

        private void ReadNamed(string name, string argument)
        {
            if (m_Context.Styles != null && m_Context.Styles.TryGet(name, out DialogueTextStyle style))
            {
                m_Open.Push(new OpenSpan(name, m_Text.Length, style.Colour, style.Blink, DialogueTextSpan.NO_SPEED));
            }
            else if (m_Context.Words.TryGetCommand(name, argument, out string text))
            {
                m_Text.Append(text);
            }
            else
            {
                m_Problems?.Add($"{{{name}}} is not a command or a declared style");
            }
        }

        private void AddIcon(string icon)
        {
            m_Icons.Add(new DialogueIcon(m_Text.Length, icon));
            m_Text.Append(DialogueText.ICON);
        }

        private void OpenTyping(string name, float speed)
        {
            m_Open.Push(new OpenSpan(name, m_Text.Length, null, false, IsTyped(name) ? speed : DialogueTextSpan.NO_SPEED));
        }

        // The speaker's line and a menu's text are shown whole, so a command of the typing's does nothing in them.
        private bool IsTyped(string command)
        {
            if (m_InSpeaker)
            {
                m_Problems?.Add($"{{{command}}} does nothing between the speaker's brackets, as their line is never typed");
            }
            else if (m_Context.InMenu)
            {
                m_Problems?.Add($"{{{command}}} does nothing in a menu, whose text is never typed");
            }

            return !m_InSpeaker && !m_Context.InMenu;
        }

        private bool IsBlank()
        {
            for (int i = 0; i < m_Text.Length; i++)
            {
                if (!char.IsWhiteSpace(m_Text[i]))
                {
                    return false;
                }
            }

            return true;
        }

        private void Close(string name)
        {
            if (m_Open.Count == 0 || m_Open.Peek().Name != name)
            {
                string expected = m_Open.Count == 0 ? "nothing is open" : $"{{/{m_Open.Peek().Name}}} closes first";
                m_Problems?.Add($"{{/{name}}} does not match: {expected}");
                return;
            }

            AddSpan(m_Open.Pop());
        }

        private void AddSpan(OpenSpan span)
        {
            m_Spans.Add(new DialogueTextSpan(span.Start, m_Text.Length, span.Colour, span.Blink, span.Speed));
        }

        // The number a word's form is chosen by, taking from what is written after it which of the two amounts it is.
        private bool TryReadNumber(string number, ref string after, out long value)
        {
            if (number != DialogueMarkup.AMOUNT)
            {
                return TryReadVariable(number, out value);
            }

            SplitAmount(after, out int place, out after);

            return TryReadAmount(place, out value);
        }

        // One of the message's variables by its slot, or one of the map's by its name.
        private bool TryReadVariable(string variable, out long value)
        {
            IReadOnlyList<int> variables = m_Context.Variables;

            if (!int.TryParse(variable, NumberStyles.None, CultureInfo.InvariantCulture, out int slot))
            {
                return m_Context.Words.TryGetNumber(variable, out value);
            }

            value = variables != null && slot < variables.Count ? variables[slot] : 0;

            return !m_Context.InMenu && slot < DialogueMarkup.MESSAGE_VARIABLE_COUNT;
        }

        private bool TryReadAmount(int place, out long value)
        {
            long? amount = m_Context.Amounts == null ? null : m_Context.Amounts[place];

            value = amount ?? 0;

            return amount.HasValue;
        }

        private static void SplitAmount(string written, out int place, out string rest)
        {
            SplitFirst(written, out string first, out string after);

            bool isSecond = first == SECOND;

            place = isSecond ? 1 : 0;
            rest  = isSecond ? after : written;
        }

        private static string Written(string command, string argument)
        {
            return argument.Length == 0 ? $"{{{command}}}" : $"{{{command} {argument}}}";
        }

        private static bool TryParseNumber(string value, out float number)
        {
            return float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out number);
        }

        private static void SplitFirst(string written, out string first, out string rest)
        {
            int space = written.IndexOf(' ');

            first = space < 0 ? written : written.Substring(0, space);
            rest  = space < 0 ? string.Empty : written.Substring(space + 1).Trim();
        }

#if UNITY_EDITOR
        private void CheckForms(string argument, int count, string language)
        {
            int needed = PluralForms.CountIn(language);

            if (count != needed)
            {
                string rule = PluralForms.Knows(language) ? string.Empty : ", read by English's rule as Core has none for it";

                m_Problems?.Add($"{{{DialogueMarkup.PLURAL} {argument}}} gives {count} form(s) of its word, and {language} has {needed}{rule}: write one for each, with '{FORM_SEPARATOR}' between them");
            }
        }

        // The framework's command is read before a style, and a style before a game's command, so the other of the two
        // would be ignored without a word.
        private void CheckNameIsOnlyOneThing(string name)
        {
            if (m_Problems == null)
            {
                return;
            }

            bool isFrameworks = DialogueMarkup.IsCommand(name);
            bool isStyle      = m_Context.Styles != null && m_Context.Styles.TryGet(name, out DialogueTextStyle _);

            if (isFrameworks && isStyle)
            {
                m_Problems.Add($"{{{name}}} is a command of the framework's and a declared style: rename the style");
            }
            else if ((isFrameworks || isStyle) && m_Context.Words.TryGetCommand(name, string.Empty, out string _))
            {
                m_Problems.Add($"{{{name}}} is a command of the game's and {(isStyle ? "a declared style" : "one of the framework's")}: rename the game's");
            }
        }
#endif

        private readonly struct OpenSpan
        {
            internal readonly string Name;
            internal readonly int    Start;
            internal readonly Color? Colour;
            internal readonly bool   Blink;
            internal readonly float  Speed;

            internal OpenSpan(string name, int start, Color? colour, bool blink, float speed)
            {
                Name   = name;
                Start  = start;
                Colour = colour;
                Blink  = blink;
                Speed  = speed;
            }
        }
    }
}
