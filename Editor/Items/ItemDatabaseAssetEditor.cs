using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Inspector for <see cref="ItemDatabaseAsset" />: its kinds and items, Add Core's Effects, what stops it being
    /// exported, whether the file a player reads holds it as it is, and the Export that writes that file.
    /// </summary>
    [CustomEditor(typeof(ItemDatabaseAsset))]
    internal sealed class ItemDatabaseAssetEditor : UnityEditor.Editor
    {
        private const string NEW_NAME = "NewItem";

        private const string EXPORTED = "The file holds these items as they are.";
        private const string STALE    = "The file is out of date: play mode reads it as it was last exported, and a build refuses it.";

        private HelpBox m_Problems;
        private Label   m_State;
        private Button  m_Export;
        private Button  m_AddCoreEffects;

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = DatabaseInspector.Create(serializedObject, ItemDatabaseAsset.ITEMS, ItemEntry.NAME, NEW_NAME, null);

            m_AddCoreEffects = new Button(AddCoreEffects)
            {
                text    = "Add Core's Effects",
                tooltip = "Declare Heal, Revive and Camp, which Core has code for, and correct what each reads where it differs; their sounds are kept"
            };
            m_Problems = new HelpBox(string.Empty, HelpBoxMessageType.Error);
            m_State    = new Label();
            m_Export   = new Button(Export)
            {
                text    = "Export",
                tooltip = $"Write the items, their kinds and the kinds' icons to {ItemExport.FILE_PATH}, which play mode and a build read"
            };

            root.Add(m_AddCoreEffects);
            root.Add(m_Problems);
            root.Add(m_State);
            root.Add(m_Export);

            Show();

            root.TrackSerializedObjectValue(serializedObject, _ => Show());

            return root;
        }

        private void Show()
        {
            ItemDatabaseAsset database = (ItemDatabaseAsset)target;
            string[]          problems = ItemExport.Problems(database);

            m_Problems.text          = string.Join("\n", problems);
            m_Problems.style.display = problems.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            m_State.text             = ItemExport.IsExported(database) ? EXPORTED : STALE;

            m_Export.SetEnabled(problems.Length == 0);
        }

        private void AddCoreEffects()
        {
            serializedObject.Update();
            CoreEffectDeclarations.AddTo(serializedObject, ItemDatabaseAsset.EFFECTS, CoreEffectDeclarations.Items);
        }

        private void Export()
        {
            ItemExport.Export((ItemDatabaseAsset)target);
            Show();
        }
    }
}
