using System.Collections.Generic;
using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Input;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.Text;

namespace RPGFramework.Core.Tests.Dialogue
{
    internal static class Markup
    {
        private const string CONFIRM = "Cross";

        internal static DialogueText Parse(string source, out List<string> problems, int[] variables = null)
        {
            return Parse(source, new FakeButtonNames(CONFIRM), new FakeDialogueWords(), null, variables, out problems);
        }

        /// <summary>The same, Confirm drawn as <paramref name="icon" /> rather than named.</summary>
        internal static DialogueText ParseWithIcon(string source, string icon, out List<string> problems)
        {
            return Parse(source, new FakeButtonNames(CONFIRM, icon), new FakeDialogueWords(), null, null, out problems);
        }

        /// <summary>The same, on a panel drawn with <paramref name="icons" />.</summary>
        internal static DialogueText ParseWithSprites(string source, SpriteAsset icons, out List<string> problems)
        {
            return Parse(source, new FakeButtonNames(CONFIRM), new FakeDialogueWords(), icons, null, out problems);
        }

        /// <summary>The same, its commands standing for <paramref name="words" />.</summary>
        internal static DialogueText Parse(string source, IDialogueWords words, out List<string> problems, params int[] variables)
        {
            return Parse(source, new FakeButtonNames(CONFIRM), words, null, variables, out problems);
        }

        /// <summary>The first page of a line, its speaker with it.</summary>
        internal static DialogueText ParsePage(string source, IDialogueWords words, out List<string> problems)
        {
            DialogueTextStyles styles = Styles();

            problems = new List<string>();

            DialogueText text = DialogueMarkup.Parse(DialogueUtils.ParseIntoPages(source).Pages[0], new DialogueMarkupContext(null, styles, new FakeButtonNames(CONFIRM), null, words), problems);

            Object.DestroyImmediate(styles);

            return text;
        }

        private static DialogueText Parse(string source, IButtonNames buttons, IDialogueWords words, SpriteAsset icons, int[] variables, out List<string> problems)
        {
            DialogueTextStyles styles = Styles();

            problems = new List<string>();

            DialogueText text = DialogueMarkup.Parse(source, new DialogueMarkupContext(variables, styles, buttons, icons, words), problems);

            Object.DestroyImmediate(styles);

            return text;
        }

        /// <summary>A menu's text, describing something whose effect is given <paramref name="amounts" />; null for text describing nothing.</summary>
        internal static DialogueText ParseMenuText(string source, IDialogueWords words, long?[] amounts, out List<string> problems)
        {
            return ParseNotice(source, words, amounts, null, out problems);
        }

        /// <summary>What using something says, its effect having done <paramref name="amounts" /> to <paramref name="name" />; null for no one.</summary>
        internal static DialogueText ParseNotice(string source, IDialogueWords words, long?[] amounts, string name, out List<string> problems)
        {
            DialogueTextStyles styles = Styles();

            problems = new List<string>();

            DialogueText text = DialogueMarkup.Parse(source, DialogueMarkupContext.InAMenu(amounts, name, styles, new FakeButtonNames(CONFIRM), null, words), problems);

            Object.DestroyImmediate(styles);

            return text;
        }

        internal static string[] Validate(string source)
        {
            return Validate(source, new FakeDialogueWords());
        }

        internal static string[] Validate(string source, IDialogueWords words)
        {
            DialogueTextStyles styles   = Styles();
            string[]           problems = DialogueMarkup.Validate(source, new DialogueMarkupContext(null, styles, new FakeButtonNames(CONFIRM), null, words));

            Object.DestroyImmediate(styles);

            return problems;
        }

        internal static string[] MarksIn(string source)
        {
            return DialogueMarkup.MarksIn(source, new DialogueMarkupContext(null, null, new FakeButtonNames(CONFIRM), null, new FakeDialogueWords()));
        }

        internal static bool Same(Color a, Color b)
        {
            bool same = Mathf.Abs(a.r - b.r) < 0.01f && Mathf.Abs(a.g - b.g) < 0.01f && Mathf.Abs(a.b - b.b) < 0.01f && Mathf.Abs(a.a - b.a) < 0.01f;

            return same;
        }

        /// <summary>A location in yellow, and a task in red that blinks, authored as the styles' inspector authors them.</summary>
        private static DialogueTextStyles Styles()
        {
            DialogueTextStyles styles = ScriptableObject.CreateInstance<DialogueTextStyles>();
            SerializedObject   asset  = new SerializedObject(styles);
            SerializedProperty list   = asset.FindProperty("m_Styles");

            list.arraySize = 2;

            Author(list.GetArrayElementAtIndex(0), "Location", Color.yellow, false);
            Author(list.GetArrayElementAtIndex(1), "Task", Color.red, true);

            asset.ApplyModifiedPropertiesWithoutUndo();

            return styles;
        }

        private static void Author(SerializedProperty style, string name, Color colour, bool blink)
        {
            style.FindPropertyRelative("m_Name").stringValue  = name;
            style.FindPropertyRelative("m_Colour").colorValue = colour;
            style.FindPropertyRelative("m_Blink").boolValue   = blink;
        }
    }
}
