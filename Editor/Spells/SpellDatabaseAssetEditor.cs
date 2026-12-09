using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Inspector for <see cref="SpellDatabaseAsset" />: its effects and spells, Add Core's Effects, what stops it being
    /// exported, whether the file a player reads holds it as it is, and the Export that writes that file.
    /// </summary>
    [CustomEditor(typeof(SpellDatabaseAsset))]
    internal sealed class SpellDatabaseAssetEditor : UnityEditor.Editor
    {
        private const string NEW_NAME = "NewSpell";

        private const string EXPORTED = "The file holds these spells as they are.";
        private const string STALE    = "The file is out of date: play mode reads it as it was last exported, and a build refuses it.";

        private HelpBox m_Problems;
        private Label   m_State;
        private Button  m_Export;
        private Button  m_AddCoreEffects;

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = DatabaseInspector.Create(serializedObject, SpellDatabaseAsset.SPELLS, SpellEntry.NAME, NEW_NAME, null);

            m_AddCoreEffects = new Button(AddCoreEffects)
            {
                text    = "Add Core's Effects",
                tooltip = "Declare Heal and Revive, which Core has code for, and correct what each reads where it differs; their sounds are kept"
            };
            m_Problems = new HelpBox(string.Empty, HelpBoxMessageType.Error);
            m_State    = new Label();
            m_Export   = new Button(Export)
            {
                text    = "Export",
                tooltip = $"Write the spells and their effects to {SpellExport.FILE_PATH}, which play mode and a build read"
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
            SpellDatabaseAsset database = (SpellDatabaseAsset)target;
            string[]           problems = SpellExport.Problems(database);

            m_Problems.text          = string.Join("\n", problems);
            m_Problems.style.display = problems.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            m_State.text             = SpellExport.IsExported(database) ? EXPORTED : STALE;

            m_Export.SetEnabled(problems.Length == 0);
        }

        private void AddCoreEffects()
        {
            serializedObject.Update();
            CoreEffectDeclarations.AddTo(serializedObject, SpellDatabaseAsset.EFFECTS, CoreEffectDeclarations.Spells);
        }

        private void Export()
        {
            SpellExport.Export((SpellDatabaseAsset)target);
            Show();
        }
    }
}
