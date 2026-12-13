using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The game's data in one window, its tabs listed down its left as Project Settings lists its pages: every
    /// package's sections, and a game's own, found by type (<see cref="IGameDataSection" />). A tab's page is made the
    /// first time it is shown, and edits are live, with Unity's Undo, as in the inspector. A section holding edits it has
    /// not yet saved (<see cref="IGameDataSectionChanges" />) has the window ask before it closes. Its toolbar runs the
    /// exports (<see cref="IGameDataExport" />), the shown tab's or all of them, and a tab whose data has changed since it
    /// was exported is marked.
    /// </summary>
    internal sealed class GameDataWindow : EditorWindow
    {
        private const string TITLE          = "Game Data";
        private const string SPLIT_KEY      = "GameDataSplit";
        private const string MARK           = "Mark";
        private const string STALE          = "The dot: changed since it was last exported, so what the game reads is out of date. Export writes it, and so does a player build";
        private const float  TAB_LIST_WIDTH = 160f;
        private const float  TAB_HEIGHT     = 22f;
        private const float  PADDING        = 6f;
        private const float  MARK_SIZE      = 6f;
        private const double MARK_INTERVAL  = 1.0;

        [SerializeField] private string m_Tab;

        private GameDataTab[]     m_Tabs;
        private GameDataChanges   m_Changes;
        private IGameDataExport[] m_Exports;
        private GameDataExporter  m_Exporter;
        private bool[]            m_Stale;
        private bool              m_MarksChanged;
        private double            m_MarkedAt;
        private VisualElement[]   m_Pages;
        private VisualElement     m_Content;
        private ListView          m_TabList;
        private ToolbarButton     m_ExportTab;
        private Label             m_Status;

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
            m_Tabs     = GameDataSections.Arrange(GameDataSections.Find());
            m_Changes  = new GameDataChanges(m_Tabs);
            m_Exports  = GameDataExports.Find();
            m_Exporter = new GameDataExporter(new ScriptCompilation());
            m_Stale    = new bool[m_Tabs.Length];
            m_Pages    = new VisualElement[m_Tabs.Length];
            m_Content  = new VisualElement();
            m_Content.style.flexGrow = 1;

            m_TabList = new ListView(m_Tabs, TAB_HEIGHT, MakeTabRow, BindTabRow)
            {
                selectionType = SelectionType.Single
            };

            m_TabList.selectedIndicesChanged += _ => ShowPage(m_TabList.selectedIndex);

            TwoPaneSplitView split = new TwoPaneSplitView(0, TAB_LIST_WIDTH, TwoPaneSplitViewOrientation.Horizontal)
            {
                viewDataKey = SPLIT_KEY
            };

            split.style.flexGrow = 1;
            split.Add(m_TabList);
            split.Add(m_Content);
            rootVisualElement.Add(MakeToolbar());
            rootVisualElement.Add(split);

            if (m_Tabs.Length > 0)
            {
                m_TabList.SetSelection(Mathf.Max(0, IndexOfTab(m_Tab)));
            }

            MarkStaleTabs();
        }

        private void OnEnable()
        {
            ObjectChangeEvents.changesPublished += OnChangesPublished;
            EditorApplication.projectChanged    += OnProjectChanged;
        }

        private void OnDisable()
        {
            ObjectChangeEvents.changesPublished -= OnChangesPublished;
            EditorApplication.projectChanged    -= OnProjectChanged;
        }

        private void OnFocus()
        {
            m_MarksChanged = true;
        }

        // Polled rather than told, so a section needs nothing of the window to report its changes. The marks are worked
        // out again at most once a second, as an export can take a moment to tell.
        private void OnInspectorUpdate()
        {
            if (m_Changes != null)
            {
                hasUnsavedChanges = m_Changes.HasUnsavedChanges;
            }

            if (m_MarksChanged && m_Stale != null && EditorApplication.timeSinceStartup - m_MarkedAt >= MARK_INTERVAL)
            {
                MarkStaleTabs();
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

        private void OnChangesPublished(ref ObjectChangeEventStream stream)
        {
            m_MarksChanged = true;
        }

        private void OnProjectChanged()
        {
            m_MarksChanged = true;
        }

        private VisualElement MakeToolbar()
        {
            Toolbar toolbar = new Toolbar();

            m_ExportTab = new ToolbarButton(() => Export(GameDataExports.OfTab(m_Exports, m_Tab), false))
            {
                text    = "Export",
                tooltip = "Write what a player reads of this tab's data"
            };

            ToolbarButton exportAll = new ToolbarButton(() => Export(m_Exports, false))
            {
                text    = "Export All",
                tooltip = "Write what a player reads of every tab's data, in order: one refused leaves the rest to run"
            };

            ToolbarButton rebuildAll = new ToolbarButton(() => Export(m_Exports, true))
            {
                text    = "Rebuild All",
                tooltip = "Export All, building every bundle afresh rather than only those whose data changed"
            };

            m_Status = new Label();
            m_Status.style.unityTextAlign = TextAnchor.MiddleLeft;
            m_Status.style.paddingLeft    = PADDING;

            toolbar.Add(m_ExportTab);
            toolbar.Add(exportAll);
            toolbar.Add(rebuildAll);
            toolbar.Add(m_Status);

            return toolbar;
        }

        // An export reads what is saved, so edits a section holds unsaved would be left out.
        private void Export(IGameDataExport[] exports, bool rebuild)
        {
            if (m_Changes.HasUnsavedChanges)
            {
                int choice = EditorUtility.DisplayDialogComplex(TITLE, "An export reads what is saved. Save the changes first?", "Save", "Cancel", "Export without them");

                if (choice == 1)
                {
                    return;
                }

                if (choice == 0)
                {
                    SaveChanges();
                }
            }

            GameDataExportReport report  = m_Exporter.Run(exports, rebuild);
            int                  refused = report.RefusedCount;

            if (refused > 0)
            {
                Debug.LogError($"{TITLE}: {refused} of {exports.Length} export(s) refused\n{report.Describe()}");

                m_Status.text = $"{exports.Length - refused} exported, {refused} refused: see the console";
            }
            else
            {
                Debug.Log($"{TITLE}: exported\n{report.Describe()}");

                m_Status.text = $"{exports.Length} exported";
            }

            MarkStaleTabs();
        }

        private void MarkStaleTabs()
        {
            for (int i = 0; i < m_Tabs.Length; i++)
            {
                m_Stale[i] = !GameDataExports.AreExported(GameDataExports.OfTab(m_Exports, m_Tabs[i].Name));
            }

            m_MarksChanged = false;
            m_MarkedAt     = EditorApplication.timeSinceStartup;

            m_TabList.RefreshItems();
        }

        private void ShowPage(int index)
        {
            if (index < 0)
            {
                return;
            }

            m_Tab = m_Tabs[index].Name;

            m_ExportTab.SetEnabled(GameDataExports.OfTab(m_Exports, m_Tab).Length > 0);
            m_Status.text = string.Empty;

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

        private static VisualElement MakeTabRow()
        {
            VisualElement row   = new VisualElement();
            Label         label = new Label();

            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems    = Align.Center;

            label.style.flexGrow       = 1;
            label.style.unityTextAlign = TextAnchor.MiddleLeft;
            label.style.paddingLeft    = PADDING;

            row.Add(label);
            row.Add(MakeMark());

            return row;
        }

        // A dot rather than a character, as the editor's font draws few symbols.
        private static VisualElement MakeMark()
        {
            VisualElement mark = new VisualElement { name = MARK };

            mark.style.width                   = MARK_SIZE;
            mark.style.height                  = MARK_SIZE;
            mark.style.marginRight             = PADDING;
            mark.style.backgroundColor         = new Color(0.96f, 0.76f, 0.19f);
            mark.style.borderTopLeftRadius     = MARK_SIZE / 2f;
            mark.style.borderTopRightRadius    = MARK_SIZE / 2f;
            mark.style.borderBottomLeftRadius  = MARK_SIZE / 2f;
            mark.style.borderBottomRightRadius = MARK_SIZE / 2f;

            return mark;
        }

        private void BindTabRow(VisualElement row, int index)
        {
            Label         label = row.Q<Label>();
            VisualElement mark  = row.Q(MARK);

            label.text         = m_Tabs[index].Name;
            row.tooltip        = m_Stale[index] ? STALE : string.Empty;
            mark.style.display = m_Stale[index] ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
