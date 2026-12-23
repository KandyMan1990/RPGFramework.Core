using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Dialogue.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor.Dialogue
{
    /// <summary>
    /// A page of dialogue drawn by the same <see cref="DialogueTextView" /> the game uses, so what the editor shows
    /// is what a player sees: the colours, the flashing, the speeds and pauses in the typing, and the marker under a page
    /// another follows.
    /// </summary>
    internal sealed class DialoguePreviewElement : VisualElement
    {
        private const string STYLE_SHEET = "Packages/com.rpgframework.core/Runtime/UI Toolkit/UIShared.uss";
        private const string MARKER      = "dialogue-window-next-page";

        private readonly DialogueTextView m_View;
        private readonly VisualElement    m_Marker;

        private bool m_IsMarked;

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

            m_View = new DialogueTextView(label);

            schedule.Execute(Tick).Every(0);
        }

        /// <param name="isLast">Whether no page follows it, so it is never marked.</param>
        /// <param name="typed">Type it out as the game does, rather than showing it all at once.</param>
        public void Show(DialoguePage page, DialogueMarkupContext context, bool isLast, bool typed)
        {
            m_IsMarked = page.IsMarked && !isLast;

            m_View.Show(DialogueMarkup.Parse(page, context, null));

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
        }
    }
}
