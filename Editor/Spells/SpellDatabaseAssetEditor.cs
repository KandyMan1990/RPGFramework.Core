using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Inspector for <see cref="SpellDatabaseAsset" />: its spells master–detail, Add Core's Effects, and its export through the
    /// Game Data window's own.
    /// </summary>
    [CustomEditor(typeof(SpellDatabaseAsset))]
    internal sealed class SpellDatabaseAssetEditor : UnityEditor.Editor
    {
        private const string NEW_NAME = "NewSpell";

        private const string EXPORTED = "The file holds these spells as they are.";
        private const string STALE    = "The file is out of date: play mode reads it as it was last exported, and a build refuses it.";

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = DatabaseInspector.Create(serializedObject, SpellDatabaseAsset.SPELLS, SpellEntry.NAME, NEW_NAME, null);

            root.Add(new Button(AddCoreEffects)
            {
                text    = "Add Core's Effects",
                tooltip = "Declare Heal, Revive and Cure, which Core has code for, and correct what each reads where it differs; their sounds are kept"
            });
            root.Add(new ExportPanel(serializedObject, new SpellFileExport(), EXPORTED, STALE, $"Write the spells and their effects to {SpellExport.FILE_PATH}, which play mode and a build read", new ScriptCompilation()));

            return root;
        }

        private void AddCoreEffects()
        {
            serializedObject.Update();
            CoreEffectDeclarations.AddTo(serializedObject, SpellDatabaseAsset.EFFECTS, CoreEffectDeclarations.Spells);
        }
    }
}
