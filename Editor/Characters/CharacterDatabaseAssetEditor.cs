using System.Collections.Generic;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Inspector for <see cref="CharacterDatabaseAsset" />: its characters master–detail, each with its starting values from
    /// the Variable Map's Roster, Delete's question listing each equipment piece that names a character among those who
    /// may wear it, and its export through the Game Data window's own.
    /// </summary>
    [CustomEditor(typeof(CharacterDatabaseAsset))]
    internal sealed class CharacterDatabaseAssetEditor : UnityEditor.Editor
    {
        private const string NEW_NAME = "NewCharacter";

        private const string EXPORTED = "The file holds these characters as they are.";
        private const string STALE    = "The file is out of date: play mode reads it as it was last exported, and a build refuses it.";

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = DatabaseInspector.Create(serializedObject, CharacterDatabaseAsset.CHARACTERS, CharacterEntry.NAME, NEW_NAME, PiecesWornBy, CharacterStartingValues.Create);

            root.Add(new ExportPanel(serializedObject, new CharacterFileExport(), EXPORTED, STALE,
                                     $"Write the characters and their portraits to {CharacterExport.FILE_PATH}, which play mode and a build read", new ScriptCompilation()));

            return root;
        }

        private static string[] PiecesWornBy(string character)
        {
            List<string> pieces = new List<string>();
            string[]     paths  = DatabaseExport.ProjectDatabasePaths<EquipmentDatabaseAsset>();

            for (int i = 0; i < paths.Length; i++)
            {
                EquipmentDatabaseAsset database = AssetDatabase.LoadAssetAtPath<EquipmentDatabaseAsset>(paths[i]);

                for (int j = 0; j < database.Pieces.Count; j++)
                {
                    EquipmentEntry piece = database.Pieces[j];

                    if (piece != null && Wears(piece, character))
                    {
                        pieces.Add(PieceName(piece));
                    }
                }
            }

            return pieces.ToArray();
        }

        private static bool Wears(EquipmentEntry piece, string character)
        {
            for (int i = 0; i < piece.WornBy.Count; i++)
            {
                if (piece.WornBy[i] == character)
                {
                    return true;
                }
            }

            return false;
        }

        private static string PieceName(EquipmentEntry piece) => "the equipment " + piece.Name;
    }
}
