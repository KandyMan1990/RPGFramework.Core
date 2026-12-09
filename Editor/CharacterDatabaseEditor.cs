using System.Collections.Generic;
using RPGFramework.Core.Databases;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Inspector for <see cref="CharacterDatabase" />: its characters master–detail, each with its starting values from
    /// the Variable Map's Roster, Delete's question listing each equipment piece that names a character among those who
    /// may wear it.
    /// </summary>
    [CustomEditor(typeof(CharacterDatabase))]
    internal sealed class CharacterDatabaseEditor : UnityEditor.Editor
    {
        private const string NEW_NAME = "NewCharacter";

        public override VisualElement CreateInspectorGUI()
            => DatabaseInspector.Create(serializedObject, CharacterDatabase.CHARACTERS, CharacterDefinition.NAME, NEW_NAME, PiecesWornBy, CharacterStartingValues.Create);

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
