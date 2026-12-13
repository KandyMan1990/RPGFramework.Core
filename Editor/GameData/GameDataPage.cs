using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// A tab's page that scrolls, as tall as its window at least. A list on it (<see cref="EntryListView" />) takes the
    /// height the rest leaves, so the page scrolls only where everything no longer fits with the list at its least.
    /// </summary>
    internal sealed class GameDataPage : ScrollView
    {
        internal GameDataPage() : base(ScrollViewMode.Vertical)
        {
            style.flexGrow                   = 1;
            contentContainer.style.minHeight = Length.Percent(100f);
        }

        /// <summary>Grows <paramref name="list" />, and everything it is in, into the height the page has left.</summary>
        internal void Fill(VisualElement list)
        {
            for (VisualElement element = list; element != contentContainer; element = element.hierarchy.parent)
            {
                Foldout section = element as Foldout;

                if (section == null)
                {
                    element.style.flexGrow = 1;
                    continue;
                }

                // A folded section gives its height back. One restored folded tells only of its first layout.
                section.RegisterValueChangedCallback(_ => GrowWhileOpen(section));
                section.RegisterCallback<GeometryChangedEvent>(_ => GrowWhileOpen(section));
                GrowWhileOpen(section);
            }
        }

        private static void GrowWhileOpen(Foldout section)
        {
            section.style.flexGrow = section.value ? 1 : 0;
        }
    }
}
