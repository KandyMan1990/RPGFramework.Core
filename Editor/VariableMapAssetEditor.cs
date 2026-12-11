using System.Collections.Generic;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Inspector for <see cref="VariableMapAsset" />: the banks' sizes, the required variables while any are missing,
    /// validation, and the variables master–detail, filtered by bank.<br /><br />
    /// The point of this inspector is that <b>offsets are never typed</b>. A variable is declared by name,
    /// bank and width, and the map decides where it goes. Hand-assigned offsets are how a memory map
    /// ends up with variables silently sharing bytes.
    /// </summary>
    [CustomEditor(typeof(VariableMapAsset))]
    internal sealed class VariableMapAssetEditor : UnityEditor.Editor
    {
        private VariableMapAsset m_Map;
        private IVariableMap     m_IMap;

        private Label         m_PersistentSizeLabel;
        private Label         m_SessionSizeLabel;
        private Label         m_TempSizeLabel;
        private Label         m_SettingsSizeLabel;
        private VisualElement m_Required;
        private HelpBox       m_MissingRequired;
        private VisualElement m_ValidationResults;

        public override VisualElement CreateInspectorGUI()
        {
            m_Map  = (VariableMapAsset)target;
            m_IMap = m_Map;

            Repair();

            VisualElement root = new VisualElement();

            root.Add(BuildBankSummary());
            root.Add(BuildRequired());
            root.Add(BuildValidation());
            root.Add(BuildVariables());

            // Keep the derived labels honest when the list is edited, or undone.
            root.TrackSerializedObjectValue(serializedObject, _ =>
                                                              {
                                                                  Repair();
                                                                  RefreshDerivedLabels();
                                                              });

            RefreshDerivedLabels();

            return root;
        }

        /// <summary>
        /// Ids and offsets are the map's to give, so a variable or field without its own id — a map from before ids, one
        /// edited by hand — gets one, and a variable overlapping another is moved, as soon as either is seen. Not
        /// recorded for undo: undoing it would only bring the problem back.
        /// </summary>
        private void Repair()
        {
            int assigned = m_Map.AssignMissingIds();
            int moved    = m_Map.RelocateOverlapping();

            if (assigned + moved == 0)
            {
                return;
            }

            EditorUtility.SetDirty(m_Map);
            AssetDatabase.SaveAssetIfDirty(m_Map);

            serializedObject.Update();
        }

        private VisualElement BuildBankSummary()
        {
            VisualElement section = MakeSection("Bank sizes");

            m_PersistentSizeLabel = new Label();
            m_SessionSizeLabel    = new Label();
            m_TempSizeLabel       = new Label();
            m_SettingsSizeLabel   = new Label();

            section.Add(m_PersistentSizeLabel);
            section.Add(m_SessionSizeLabel);
            section.Add(m_TempSizeLabel);
            section.Add(m_SettingsSizeLabel);

            return section;
        }

        private VisualElement BuildRequired()
        {
            m_Required        = MakeSection("Required by the framework");
            m_MissingRequired = new HelpBox(string.Empty, HelpBoxMessageType.Warning);

            m_Required.Add(new HelpBox("A new game starts every variable at its default. The framework reads some variables itself — the module to start in, and where in it — so every map must declare them; export refuses a map that does not.", HelpBoxMessageType.Info));
            m_Required.Add(m_MissingRequired);
            m_Required.Add(new Button(OnAddMissingClicked) { text = "Add Missing Required Variables" });

            return m_Required;
        }

        private VisualElement BuildValidation()
        {
            VisualElement section = MakeSection("Validation");

            m_ValidationResults = new VisualElement();

            section.Add(new Button(OnValidateClicked) { text = "Validate" });
            section.Add(m_ValidationResults);

            return section;
        }

        private VisualElement BuildVariables()
        {
            VisualElement section   = MakeSection("Variables");
            MapVariables  variables = new MapVariables(serializedObject, RequiredVariables.CreateAll<IVariableReaders>());
            EntryListView list      = new EntryListView(variables, new SystemClipboard(), new ConfirmDialog());

            list.AddFilter(variables);

            section.Add(new
                            HelpBox("Offsets are assigned by the map: a new, copied or pasted variable takes the next id and the first gap it fits, and one that grows into the next moves it out of the way. Saves find every value by its variable's id wherever it is. Field scripts address offsets, so export the fields again after changing the map — a player build refuses fields exported against an older one.",
                                    HelpBoxMessageType.Info));
            section.Add(list);

            return section;
        }

        private static VisualElement MakeSection(string title)
        {
            VisualElement section = new VisualElement();
            section.style.marginBottom = 12;

            Label heading = new Label(title);
            heading.style.unityFontStyleAndWeight = UnityEngine.FontStyle.Bold;
            heading.style.marginBottom            = 4;

            section.Add(heading);

            return section;
        }

        private void RefreshDerivedLabels()
        {
            if (m_Map == null)
            {
                return;
            }

            RefreshRequired();

            m_PersistentSizeLabel.text = $"Persistent (saved):  {m_Map.GetRequiredBytes(MemoryBank.Persistent)} bytes";
            m_SessionSizeLabel.text    = $"Session (not saved):  {m_Map.GetRequiredBytes(MemoryBank.Session)} bytes";
            m_TempSizeLabel.text       = $"Temp (each running script's own):  {m_Map.GetRequiredBytes(MemoryBank.Temp)} bytes";
            m_SettingsSizeLabel.text   = $"Settings (the settings file):  {m_Map.GetRequiredBytes(MemoryBank.Settings)} bytes";
        }

        private void RefreshRequired()
        {
            List<string> missing = new List<string>();

            RequiredVariable[] requiredVariables = RequiredVariables.FindAll();

            for (int i = 0; i < requiredVariables.Length; i++)
            {
                RequiredVariable required = requiredVariables[i];

                if (!m_IMap.TryGetVariable(required.Name, out VariableDefinition _))
                {
                    missing.Add(required.Name);
                }
            }

            m_MissingRequired.text   = $"Missing: {string.Join(", ", missing)}";
            m_Required.style.display = missing.Count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void OnAddMissingClicked()
        {
            Undo.RecordObject(m_Map, "Add missing required variables");

            m_Map.AddMissingRequiredVariables();

            EditorUtility.SetDirty(m_Map);
            AssetDatabase.SaveAssets();

            serializedObject.Update();

            RefreshDerivedLabels();
        }

        private void OnValidateClicked()
        {
            m_ValidationResults.Clear();

            string[] problems = m_Map.Validate();

            if (problems.Length == 0)
            {
                m_ValidationResults.Add(new HelpBox("No problems found.", HelpBoxMessageType.Info));
                return;
            }

            for (int i = 0; i < problems.Length; i++)
            {
                string problem = problems[i];

                m_ValidationResults.Add(new HelpBox(problem, HelpBoxMessageType.Error));
            }
        }
    }
}
