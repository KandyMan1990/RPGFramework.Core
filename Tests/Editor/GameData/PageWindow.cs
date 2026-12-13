using System.Collections;
using RPGFramework.Core.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>
    /// A tab's page in a window of its own, holding a database's list and, below it, another section, as only a panel lays
    /// elements out. It is too short for the list at an inspector's height, and too narrow for labels sized by all of it.
    /// </summary>
    internal sealed class PageWindow
    {
        private const int   MOST_FRAMES = 300;
        private const float WIDTH       = 700f;
        private const float HEIGHT      = 440f;

        private readonly EditorWindow m_Window;

        internal ScrollView    Page { get; }
        internal EntryListView List { get; }

        internal PageWindow(params string[] items)
        {
            FakeListSection    list     = new FakeListSection(items);
            IGameDataSection[] sections = { list, new FakeSection(GameDataTabs.ITEMS, GameDataTabs.ITEMS_ORDER + 10, "Another") };

            List     = list.List;
            Page     = GameDataPages.Make(new GameDataTab(GameDataTabs.ITEMS, sections)) as ScrollView;
            m_Window = ScriptableObject.CreateInstance<PanelWindow>();

            m_Window.rootVisualElement.Add(Page);
            m_Window.ShowUtility();
            m_Window.position = new Rect(100f, 100f, WIDTH, HEIGHT);
        }

        internal Foldout Section => Page.Q<Foldout>();

        /// <summary>Repaints until the layout has settled: a change made as one is worked out is in the next.</summary>
        internal IEnumerator LayOut()
        {
            const int SETTLED = 5;

            float height = 0f;
            int   same   = 0;

            for (int i = 0; i < MOST_FRAMES && same < SETTLED; i++)
            {
                m_Window.Repaint();

                yield return null;

                float laidOut = Section.layout.height;

                same   = laidOut > 0f && Mathf.Approximately(laidOut, height) ? same + 1 : 0;
                height = laidOut;
            }
        }

        internal void Close()
        {
            m_Window.Close();
        }

        internal sealed class PanelWindow : EditorWindow
        {
        }
    }
}
