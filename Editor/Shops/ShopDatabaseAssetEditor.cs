using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Inspector for <see cref="ShopDatabaseAsset" />: its trade sound, its shops master–detail, and its export through the
    /// Game Data window's own.
    /// </summary>
    [CustomEditor(typeof(ShopDatabaseAsset))]
    internal sealed class ShopDatabaseAssetEditor : UnityEditor.Editor
    {
        private const string NEW_NAME = "NewShop";

        private const string EXPORTED = "The file holds these shops as they are.";
        private const string STALE    = "The file is out of date: play mode reads it as it was last exported, and a build refuses it.";

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = DatabaseInspector.Create(serializedObject, ShopDatabaseAsset.SHOPS, ShopEntry.NAME, NEW_NAME, null);

            root.Add(new ExportPanel(serializedObject, new ShopFileExport(), EXPORTED, STALE,
                                     $"Write every shop and its wares to {ShopExport.FILE_PATH}, which play mode and a build read", new ScriptCompilation()));

            return root;
        }
    }
}
