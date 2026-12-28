using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Inspector for <see cref="StatusDatabaseAsset" />: its statuses master–detail, Add the Usual Statuses, and its export
    /// through the Game Data window's own.
    /// </summary>
    [CustomEditor(typeof(StatusDatabaseAsset))]
    internal sealed class StatusDatabaseAssetEditor : UnityEditor.Editor
    {
        private const string NEW_NAME = "NewStatus";

        private const string EXPORTED = "The file holds these statuses as they are.";
        private const string STALE    = "The file is out of date: play mode reads it as it was last exported, and a build refuses it.";

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = DatabaseInspector.Create(serializedObject, StatusDatabaseAsset.STATUSES, StatusEntry.NAME, NEW_NAME, null);

            root.Add(new Button(AddUsualStatuses)
            {
                text    = "Add the Usual Statuses",
                tooltip = "Add each of Poison, Blind, Silence, Petrify, Zombie and Berserk the database lacks; give each its icon and its name's key"
            });
            root.Add(new ExportPanel(serializedObject, new StatusFileExport(), EXPORTED, STALE,
                                     $"Write the statuses and their icons to {StatusExport.FILE_PATH}, which play mode and a build read", new ScriptCompilation()));

            return root;
        }

        private void AddUsualStatuses()
        {
            serializedObject.Update();
            UsualStatuses.AddTo(serializedObject);
        }
    }
}
