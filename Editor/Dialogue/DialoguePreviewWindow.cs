using System.Collections.Generic;
using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Input;
using RPGFramework.Localisation.Editor;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor.Dialogue
{
    /// <summary>
    /// Paste a line from a sheet and see it as a player will: typed out, with its styles, pauses and flashing, and
    /// with any markup mistakes listed. The same parser and renderer the game uses, so nothing here can disagree
    /// with play.
    /// </summary>
    internal sealed class DialoguePreviewWindow : EditorWindow
    {
        private const string HELP = "Paste a line from a sheet to see it as players will. [Name] at the start names the speaker and {NewPage} starts a page, "
                                    + "{NewPage Unmarked} one with no arrow before it, where your window's layout has an arrow.\n"
                                    + "Words: {Character Knight}, {Member 0}, {Text Items/Potion}, {Var 0}, {Var 0 plain}, {Var 0 hex}, {Plural 0 potion|potions}, "
                                    + "{Button Confirm}, here the keyboard's, {Icon Name}, shown here by its name, and the game's own commands.\n"
                                    + "Looks: {Name}…{/Name} uses a style, {Colour #2CE2DD}…{/Colour} and {Blink}…{/Blink} style it directly.\n"
                                    + "Typing: {Wait 1}, {Speed 0.5}…{/Speed}, {Instant}…{/Instant} and {Mark Name}, a point a script can wait for, named under the line as the typing passes it.";

        private const string DEFAULT_LANGUAGE = "en-GB";

        [SerializeField] private string             m_Source    = "You found a {KeyItem}sword{/KeyItem}!{Wait 1} You have {Var 0} gold.";
        [SerializeField] private int[]              m_Variables = new int[DialogueMarkup.MESSAGE_VARIABLE_COUNT];
        [SerializeField] private float              m_Speed     = 40f;
        [SerializeField] private DialogueTextStyles m_Styles;
        [SerializeField] private string             m_Language  = DEFAULT_LANGUAGE;

        private ProjectDialogueWords        m_Words;
        private IButtonNames                m_Buttons;
        private SpriteAsset                 m_Icons;
        private DialoguePreviewElement      m_Preview;
        private HelpBox                     m_Problems;
        private Label                       m_PageLabel;
        private IReadOnlyList<DialoguePage> m_Pages;
        private int                         m_Page;

        /// <summary>
        /// Opens as a tab beside the Scene view: a floating window drops behind the main editor window on macOS as soon
        /// as anything else is clicked.
        /// </summary>
        [MenuItem("RPG Framework/Dialogue/Dialogue Preview")]
        public static void Open()
        {
            GetWindow<DialoguePreviewWindow>("Dialogue Preview", typeof(SceneView));
        }

        private void CreateGUI()
        {
            if (m_Variables == null || m_Variables.Length != DialogueMarkup.MESSAGE_VARIABLE_COUNT)
            {
                m_Variables = new int[DialogueMarkup.MESSAGE_VARIABLE_COUNT];
            }

            if (m_Styles == null)
            {
                m_Styles = ProjectDialogueStyles.Find();
            }

            ILocalisationFiles files     = new LocalisationFiles();
            List<string>       languages = new List<string>(files.Languages);

            if (languages.Count == 0)
            {
                languages.Add(DEFAULT_LANGUAGE);
            }

            if (!languages.Contains(m_Language))
            {
                m_Language = languages[0];
            }

            m_Buttons = new ProjectButtonNames();
            m_Icons   = ProjectDialogueIcons.Find();
            FindWords(files);

            VisualElement root = rootVisualElement;
            root.style.paddingLeft   = 8;
            root.style.paddingRight  = 8;
            root.style.paddingTop    = 8;
            root.style.paddingBottom = 8;

            root.Add(new HelpBox(HELP, HelpBoxMessageType.Info));

            ObjectField styles = new ObjectField("Styles") { objectType = typeof(DialogueTextStyles), value = m_Styles };
            styles.RegisterValueChangedCallback(e =>
                                                {
                                                    m_Styles = (DialogueTextStyles)e.newValue;
                                                    Refresh(true);
                                                });
            root.Add(styles);

            DropdownField language = new DropdownField("Language", languages, m_Language) { tooltip = "The language names and words are read in, numbers written and plural forms chosen, as the text was last generated" };
            language.RegisterValueChangedCallback(e =>
                                                  {
                                                      m_Language       = e.newValue;
                                                      m_Words.Language = m_Language;
                                                      Refresh(false);
                                                  });
            root.Add(language);

            TextField source = new TextField("Text") { multiline = true, value = m_Source };
            source.style.minHeight = 60;
            source.style.whiteSpace = WhiteSpace.Normal;
            source.RegisterValueChangedCallback(e =>
                                                {
                                                    m_Source = e.newValue;
                                                    Refresh(true);
                                                });
            root.Add(source);

            Foldout variables = new Foldout { text = "Message variables", value = false };

            for (int i = 0; i < m_Variables.Length; i++)
            {
                int          slot  = i;
                IntegerField field = new IntegerField($"{{Var {slot}}}") { value = m_Variables[slot] };
                field.RegisterValueChangedCallback(e =>
                                                   {
                                                       m_Variables[slot] = e.newValue;
                                                       Refresh(false);
                                                   });
                variables.Add(field);
            }

            root.Add(variables);

            FloatField speed = new FloatField("Characters per second") { value = m_Speed };
            speed.RegisterValueChangedCallback(e =>
                                               {
                                                   m_Speed                       = Mathf.Max(1f, e.newValue);
                                                   m_Preview.CharactersPerSecond = m_Speed;
                                               });
            root.Add(speed);

            m_Problems = new HelpBox(string.Empty, HelpBoxMessageType.Error) { style = { marginTop = 6 } };
            root.Add(m_Problems);

            m_Preview = new DialoguePreviewElement { CharactersPerSecond = m_Speed, style = { marginTop = 6 } };
            root.Add(m_Preview);

            VisualElement controls = new VisualElement { style = { flexDirection = FlexDirection.Row, marginTop = 4 } };

            m_PageLabel = new Label { style = { flexGrow = 1, unityTextAlign = TextAnchor.MiddleLeft } };

            controls.Add(new Button(() => ShowPage(m_Page - 1)) { text = "◀" });
            controls.Add(m_PageLabel);
            controls.Add(new Button(() => ShowPage(m_Page + 1)) { text = "▶" });
            controls.Add(new Button(() => ShowPage(m_Page)) { text = "Replay" });
            controls.Add(new Button(() => m_Preview.Skip()) { text = "Skip" });

            root.Add(controls);

            Refresh(true);
        }

        // The project may have changed while another window was used: a character renamed, the text generated again.
        private void OnFocus()
        {
            if (m_Words != null)
            {
                FindWords(new LocalisationFiles());
            }
        }

        private void FindWords(ILocalisationFiles files)
        {
            m_Words          = ProjectDialogueWords.Find(files);
            m_Words.Language = m_Language;
        }

        private DialogueMarkupContext ContextWith(SpriteAsset icons)
        {
            return new DialogueMarkupContext(m_Variables, m_Styles, m_Buttons, icons, m_Words);
        }

        /// <param name="fromStart">Go back to the first page, as when the text itself changed.</param>
        private void Refresh(bool fromStart)
        {
            string[] problems = DialogueMarkup.Validate(m_Source ?? string.Empty, ContextWith(m_Icons));

            m_Problems.text          = string.Join("\n", problems);
            m_Problems.style.display = problems.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;

            m_Pages = DialogueMarkup.ToPages(m_Source ?? string.Empty);

            ShowPage(fromStart ? 0 : m_Page);
        }

        private void ShowPage(int page)
        {
            m_Page = Mathf.Clamp(page, 0, m_Pages.Count - 1);

            m_PageLabel.text = $"  Page {m_Page + 1} of {m_Pages.Count}";

            // The editor's own text has no sprites to draw, so an icon shows as its name.
            m_Preview.Show(m_Pages[m_Page], ContextWith(null), m_Page == m_Pages.Count - 1, true);
        }
    }
}
