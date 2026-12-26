using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Dialogue.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor.Dialogue
{
    /// <summary>
    /// A page of dialogue drawn by the same <see cref="DialogueTextView" /> the game uses, so what the editor shows
    /// is what a player sees: the colours, the flashing, the speeds and pauses in the typing, and, where the project's
    /// window layout has one, the marker under a page another follows. Under it, what no player sees: the marks the typing
    /// has passed.
    /// </summary>
    internal sealed class DialoguePreviewElement : VisualElement
    {
        private const string STYLE_SHEET = "Packages/com.rpgframework.core/Runtime/UI Toolkit/UIShared.uss";
        private const string MARKER      = "dialogue-window-next-page";

        private readonly DialogueTextView m_View;
        private readonly VisualElement    m_Marker;
        private readonly Label            m_Marks;

        private DialogueText m_Text;
        private bool         m_IsMarked;

        public float CharactersPerSecond { get; set; } = 40f;

        public DialoguePreviewElement()
        {
            style.backgroundColor = new Color(0.27f, 0.27f, 0.27f);
            style.paddingLeft     = 10;
            style.paddingRight    = 10;
            style.paddingTop      = 8;
            style.paddingBottom   = 8;
            style.minHeight       = 48;

            Label label = new Label
                          {
                              style =
                              {
                                  color              = new Color(0.82f, 0.82f, 0.82f),
                                  fontSize           = 16,
                                  whiteSpace         = WhiteSpace.PreWrap,
                                  unityTextAlign     = TextAnchor.UpperLeft,
                                  unityTextGenerator = TextGeneratorType.Advanced
                              }
                          };

            m_Marker = new VisualElement();
            m_Marker.AddToClassList(MARKER);

            styleSheets.Add(AssetDatabase.LoadAssetAtPath<StyleSheet>(STYLE_SHEET));

            Add(label);
            Add(m_Marker);

            m_Marks = new Label { style = { color = new Color(0.62f, 0.62f, 0.62f), fontSize = 11, marginTop = 4 } };
            Add(m_Marks);

            m_View = new DialogueTextView(label);

            schedule.Execute(Tick).Every(0);
        }

        /// <param name="isLast">Whether no page follows it, so it is never marked.</param>
        /// <param name="typed">Type it out as the game does, rather than showing it all at once.</param>
        public void Show(DialoguePage page, DialogueMarkupContext context, bool isLast, bool typed)
        {
            m_IsMarked = page.IsMarked && !isLast && ProjectDialogueWindow.HasNextPageMarker();

            m_Text                = DialogueMarkup.Parse(page, context, null);
            m_Marks.style.display = m_Text.Marks.Count > 0 ? DisplayStyle.Flex : DisplayStyle.None;

            m_View.Show(m_Text);

            if (!typed)
            {
                m_View.SkipToEnd();
            }
        }

        public void Skip()
        {
            m_View.SkipToEnd();
        }

        private void Tick(TimerState timer)
        {
            m_View.Tick(timer.deltaTime / 1000f, CharactersPerSecond);

            m_Marker.style.visibility = m_IsMarked && !m_View.IsTyping ? Visibility.Visible : Visibility.Hidden;
            m_Marker.style.opacity    = m_View.Blink;

            m_Marks.text = MarksPassed();
        }

        private string MarksPassed()
        {
            string[] passed = new string[m_View.MarksPassed];

            for (int i = 0; i < passed.Length; i++)
            {
                passed[i] = m_Text.Marks[i].Name;
            }

            return $"Marks: {string.Join(", ", passed)}";
        }
    }
}
