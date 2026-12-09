using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Inspector for <see cref="EquipmentDatabaseAsset" />: its kinds, slots and pieces, what stops it being exported,
    /// whether the file a player reads holds it as it is, and the Export that writes that file.
    /// </summary>
    [CustomEditor(typeof(EquipmentDatabaseAsset))]
    internal sealed class EquipmentDatabaseAssetEditor : UnityEditor.Editor
    {
        private const string NEW_NAME = "NewPiece";

        private const string EXPORTED = "The file holds this equipment as it is.";
        private const string STALE    = "The file is out of date: play mode reads it as it was last exported, and a build refuses it.";

        private ICharacterNames m_Characters;
        private int             m_RosterSlots;
        private HelpBox         m_Problems;
        private Label           m_State;
        private Button          m_Export;

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = DatabaseInspector.Create(serializedObject, EquipmentDatabaseAsset.PIECES, EquipmentEntry.NAME, NEW_NAME, null);

            m_Characters  = new CharacterNames();
            m_RosterSlots = EquipmentExport.RosterSlotsInProject();
            m_Problems    = new HelpBox(string.Empty, HelpBoxMessageType.Error);
            m_State       = new Label();
            m_Export      = new Button(Export)
            {
                text    = "Export",
                tooltip = $"Write the kinds, slots and pieces to {EquipmentExport.FILE_PATH}, which play mode and a build read"
            };

            root.Add(m_Problems);
            root.Add(m_State);
            root.Add(m_Export);

            Show();

            root.TrackSerializedObjectValue(serializedObject, _ => Show());

            return root;
        }

        private void Show()
        {
            EquipmentDatabaseAsset database = (EquipmentDatabaseAsset)target;
            string[]               problems = EquipmentExport.Problems(database, m_Characters, m_RosterSlots);

            m_Problems.text          = string.Join("\n", problems);
            m_Problems.style.display = problems.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            m_State.text             = EquipmentExport.IsExported(database) ? EXPORTED : STALE;

            m_Export.SetEnabled(problems.Length == 0);
        }

        private void Export()
        {
            EquipmentExport.Export((EquipmentDatabaseAsset)target);
            Show();
        }
    }
}
