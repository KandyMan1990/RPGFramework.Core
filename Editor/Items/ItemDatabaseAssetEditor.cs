using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Inspector for <see cref="ItemDatabaseAsset" />: its items master–detail, Add Core's Effects, and its export through the
    /// Game Data window's own.
    /// </summary>
    [CustomEditor(typeof(ItemDatabaseAsset))]
    internal sealed class ItemDatabaseAssetEditor : UnityEditor.Editor
    {
        private const string NEW_NAME = "NewItem";

        private const string EXPORTED = "The file holds these items as they are.";
        private const string STALE    = "The file is out of date: play mode reads it as it was last exported, and a build refuses it.";

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = DatabaseInspector.Create(serializedObject, ItemDatabaseAsset.ITEMS, ItemEntry.NAME, NEW_NAME, null);

            root.Add(new Button(AddCoreEffects)
            {
                text    = "Add Core's Effects",
                tooltip = "Declare Heal, Revive, Camp and Cure, which Core has code for, and correct what each reads where it differs; their sounds are kept"
            });
            root.Add(new ExportPanel(serializedObject, new ItemFileExport(), EXPORTED, STALE, $"Write the items, their kinds and the kinds' icons to {ItemExport.FILE_PATH}, which play mode and a build read", new ScriptCompilation()));

            return root;
        }

        private void AddCoreEffects()
        {
            serializedObject.Update();
            CoreEffectDeclarations.AddTo(serializedObject, ItemDatabaseAsset.EFFECTS, CoreEffectDeclarations.Items);
        }
    }
}
