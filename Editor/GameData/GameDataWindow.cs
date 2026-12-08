using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The game's data in one window, its tabs listed down its left as Project Settings lists its pages: every
    /// package's sections, and a game's own, found by type (<see cref="IGameDataSection" />). A tab's page is made the
    /// first time it is shown, and edits are live, with Unity's Undo, as in the inspector. A section holding edits it has
    /// not yet saved (<see cref="IGameDataSectionChanges" />) has the window ask before it closes.
    /// </summary>
    internal sealed class GameDataWindow : EditorWindow
    {
        private const string TITLE          = "Game Data";
        private const string SPLIT_KEY      = "GameDataSplit";
        private const float  TAB_LIST_WIDTH = 160f;
        private const float  TAB_HEIGHT     = 22f;
        private const float  PADDING        = 6f;

        [SerializeField] private string m_Tab;

        private GameDataTab[]   m_Tabs;
        private GameDataChanges m_Changes;
        private VisualElement[] m_Pages;
        private VisualElement   m_Content;

        /// <summary>
        /// Opens as a tab beside the Scene view: a floating window drops behind the main editor window on macOS as soon
        /// as anything else is clicked.
        /// </summary>
        [MenuItem("RPG Framework/Game Data")]
        public static void Open()
        {
            GetWindow<GameDataWindow>(TITLE, typeof(SceneView));
        }

        private void CreateGUI()
        {
            m_Tabs    = GameDataSections.Arrange(GameDataSections.Find());
            m_Changes = new GameDataChanges(m_Tabs);
            m_Pages   = new VisualElement[m_Tabs.Length];
            m_Content = new VisualElement();
            m_Content.style.flexGrow = 1;

            string[] names = new string[m_Tabs.Length];

            for (int i = 0; i < m_Tabs.Length; i++)
            {
                names[i] = m_Tabs[i].Name;
            }

            ListView list = new ListView(names, TAB_HEIGHT, MakeTabLabel, (element, index) => ((Label)element).text = names[index])
            {
                selectionType = SelectionType.Single
            };

            list.selectedIndicesChanged += _ => ShowPage(list.selectedIndex);

            TwoPaneSplitView split = new TwoPaneSplitView(0, TAB_LIST_WIDTH, TwoPaneSplitViewOrientation.Horizontal)
            {
                viewDataKey = SPLIT_KEY
            };

            split.Add(list);
            split.Add(m_Content);
            rootVisualElement.Add(split);

            if (m_Tabs.Length > 0)
            {
                list.SetSelection(Mathf.Max(0, IndexOfTab(m_Tab)));
            }
        }

        // Polled rather than told, so a section needs nothing of the window to report its changes.
        private void OnInspectorUpdate()
        {
            if (m_Changes != null)
            {
                hasUnsavedChanges = m_Changes.HasUnsavedChanges;
            }
        }

        public override void SaveChanges()
        {
            m_Changes.SaveChanges();

            hasUnsavedChanges = m_Changes.HasUnsavedChanges;
        }

        public override void DiscardChanges()
        {
            m_Changes.DiscardChanges();

            hasUnsavedChanges = false;
        }

        private void OnDestroy()
        {
            if (m_Changes != null)
            {
                m_Changes.DiscardChanges();
            }
        }

        private void ShowPage(int index)
        {
            if (index < 0)
            {
                return;
            }

            m_Tab = m_Tabs[index].Name;

            if (m_Pages[index] == null)
            {
                m_Pages[index] = GameDataPages.Make(m_Tabs[index]);
                m_Content.Add(m_Pages[index]);
            }

            for (int i = 0; i < m_Pages.Length; i++)
            {
                if (m_Pages[i] != null)
                {
                    m_Pages[i].style.display = i == index ? DisplayStyle.Flex : DisplayStyle.None;
                }
            }
        }

        private int IndexOfTab(string name)
        {
            for (int i = 0; i < m_Tabs.Length; i++)
            {
                if (m_Tabs[i].Name == name)
                {
                    return i;
                }
            }

            return -1;
        }

        private static VisualElement MakeTabLabel()
        {
            Label label = new Label();

            label.style.unityTextAlign = TextAnchor.MiddleLeft;
            label.style.paddingLeft    = PADDING;

            return label;
        }
    }
}
