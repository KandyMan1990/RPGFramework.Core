using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Inspector for <see cref="EquipmentDatabaseAsset" />: its kinds and slots, its pieces master–detail, and its export
    /// through the Game Data window's own.
    /// </summary>
    [CustomEditor(typeof(EquipmentDatabaseAsset))]
    internal sealed class EquipmentDatabaseAssetEditor : UnityEditor.Editor
    {
        private const string NEW_NAME = "NewPiece";

        private const string EXPORTED = "The file holds this equipment as it is.";
        private const string STALE    = "The file is out of date: play mode reads it as it was last exported, and a build refuses it.";

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = DatabaseInspector.Create(serializedObject, EquipmentDatabaseAsset.PIECES, EquipmentEntry.NAME, NEW_NAME, null);

            root.Add(new ExportPanel(serializedObject, new EquipmentFileExport(), EXPORTED, STALE,
                                     $"Write the kinds, slots and pieces to {EquipmentExport.FILE_PATH}, which play mode and a build read", new ScriptCompilation()));

            return root;
        }
    }
}
