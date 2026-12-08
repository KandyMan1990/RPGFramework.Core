using System;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>A tab's page in the Game Data window: its sections, each under its heading where there are several.</summary>
    internal static class GameDataPages
    {
        private const string KEY_PREFIX    = "Game Data";
        private const string KEY_SEPARATOR = "/";

        /// <summary>
        /// The page for <paramref name="tab" />: one that scrolls, unless its one section fills its tab
        /// (<see cref="GameDataFillsTabAttribute" />).
        /// </summary>
        internal static VisualElement Make(GameDataTab tab)
        {
            IGameDataSection[] sections = tab.Sections;

            if (sections.Length == 1 && FillsTab(sections[0]))
            {
                VisualElement filled  = new VisualElement();
                VisualElement content = sections[0].Create();

                filled.style.flexGrow  = 1;
                content.style.flexGrow = 1;
                filled.Add(content);

                return filled;
            }

            ScrollView page = new ScrollView(ScrollViewMode.Vertical);

            page.style.flexGrow = 1;

            if (sections.Length == 1)
            {
                page.Add(sections[0].Create());
                return page;
            }

            for (int i = 0; i < sections.Length; i++)
            {
                IGameDataSection section = sections[i];
                Foldout          foldout = new Foldout { text = section.Title, value = true, viewDataKey = FoldoutKey(tab.Name, section.Title) };

                foldout.Add(section.Create());
                page.Add(foldout);
            }

            return page;
        }

        private static bool FillsTab(IGameDataSection section) => Attribute.IsDefined(section.GetType(), typeof(GameDataFillsTabAttribute), false);

        private static string FoldoutKey(string tab, string title) => KEY_PREFIX + KEY_SEPARATOR + tab + KEY_SEPARATOR + title;
    }
}
