using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Databases;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>A section holding a database's list, inside an element as an inspector holds it.</summary>
    internal sealed class FakeListSection : IGameDataSection
    {
        internal const string TITLE = "Item Database";

        internal EntryListView List { get; }

        internal FakeListSection(params string[] items)
        {
            SerializedObject database = TestItemEntries.Database(items);

            List = TestItemEntries.List(database, new FakeClipboard(), new FakeConfirmDialog(true), null);
        }

        string IGameDataSection.Tab => GameDataTabs.ITEMS;

        int IGameDataSection.Order => GameDataTabs.ITEMS_ORDER;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create()
        {
            VisualElement inspector = new VisualElement();

            inspector.AddToClassList(InspectorElement.ussClassName);
            inspector.Add(List);

            return inspector;
        }
    }
}
