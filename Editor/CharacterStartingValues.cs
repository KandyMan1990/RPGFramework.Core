using RPGFramework.Core.Memory;
using RPGFramework.Hashing;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// A character's starting values, shown on its entry: the Roster record the Variable Map starts as that character,
    /// each field drawn as the map draws it, and a change written to the map's own default for that record.
    /// </summary>
    internal static class CharacterStartingValues
    {
        private const string HEADING = "Starting values";
        private const string NO_MAP  = "The project has no variable map, so this character has no starting values.";

        internal static VisualElement Create(string character) => Create(ProjectMap(), character);

        internal static VisualElement Create(VariableMapAsset map, string character)
        {
            VisualElement root = new VisualElement();

            root.Add(Heading());

            if (map == null)
            {
                root.Add(new HelpBox(NO_MAP, HelpBoxMessageType.Info));

                return root;
            }

            SerializedObject   asset  = new SerializedObject(map);
            SerializedProperty roster = VariableDefinitionDrawer.FindVariable(asset, CoreVariables.ROSTER);
            int                record = roster == null ? -1 : VariableDefinitionDrawer.RecordStartingAt(roster, CoreVariables.ROSTER_CHARACTER, Fnv1a64.Hash(character));

            if (record < 0)
            {
                root.Add(new HelpBox(Unnamed(character), HelpBoxMessageType.Info));

                return root;
            }

            root.Add(new Label(Source(map, record)));

            VariableDefinitionDrawer.AddRecordFields(root, roster, record);

            return root;
        }

        private static string Unnamed(string character)
        {
            string field = VariablePath.Field(CoreVariables.ROSTER, CoreVariables.ROSTER_CHARACTER);

            return $"No {CoreVariables.ROSTER} record starts as {character}. Choose {character} as a record's {field} in the Variable Map, and its starting values show here.";
        }

        private static string Source(VariableMapAsset map, int record)
        {
            string element = VariablePath.Element(CoreVariables.ROSTER, record);

            return $"{element} in {map.name}: a change here is the map's default for that record.";
        }

        private static Label Heading()
        {
            Label heading = new Label(HEADING);

            heading.style.unityFontStyleAndWeight = FontStyle.Bold;
            heading.style.marginTop               = 8;
            heading.style.marginBottom            = 2;
            heading.style.marginLeft              = 3;

            return heading;
        }

        private static VariableMapAsset ProjectMap()
        {
            string[] guids = AssetDatabase.FindAssets("t:" + nameof(VariableMapAsset));

            return guids.Length > 0 ? AssetDatabase.LoadAssetAtPath<VariableMapAsset>(AssetDatabase.GUIDToAssetPath(guids[0])) : null;
        }
    }
}
