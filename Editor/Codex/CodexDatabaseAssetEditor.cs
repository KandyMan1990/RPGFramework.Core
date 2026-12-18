using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Inspector for <see cref="CodexDatabaseAsset" />: its categories, its entries master–detail, each given an element of
    /// its category's array as it is made, and its export through the Game Data window's own.
    /// </summary>
    [CustomEditor(typeof(CodexDatabaseAsset))]
    internal sealed class CodexDatabaseAssetEditor : UnityEditor.Editor
    {
        private const string EXPORTED = "The file holds this codex as it is.";
        private const string STALE    = "The file is out of date: play mode reads it as it was last exported, and a build refuses it.";

        public override VisualElement CreateInspectorGUI()
        {
            EntryListView entries = new EntryListView(new CodexEntries(serializedObject), new SystemClipboard(), new ConfirmDialog());
            VisualElement root    = DatabaseInspector.Around(serializedObject, entries);

            root.Add(new ExportPanel(serializedObject, new CodexFileExport(), EXPORTED, STALE,
                                     $"Write every category, entry and picture to {CodexExport.FILE_PATH}, which play mode and a build read", new ScriptCompilation()));

            return root;
        }
    }
}
