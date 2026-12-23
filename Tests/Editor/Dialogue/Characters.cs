using RPGFramework.Core.Databases;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>
    /// A game's characters, authored as the database's inspector authors them: Knight and Mage, each with a name for the
    /// player to read, and Shadow, who has none.
    /// </summary>
    internal sealed class Characters
    {
        internal const string KNIGHT = "Knight";
        internal const string MAGE   = "Mage";
        internal const string SHADOW = "Shadow";

        internal const string KNIGHTS_KEY = "Characters/Knight";
        internal const string MAGES_KEY   = "Wizards/Mage";

        private readonly CharacterDatabase m_Database;

        internal Characters()
        {
            m_Database = ScriptableObject.CreateInstance<CharacterDatabase>();

            SerializedObject   asset = new SerializedObject(m_Database);
            SerializedProperty list  = asset.FindProperty(CharacterDatabase.CHARACTERS);

            list.arraySize = 3;

            Author(list.GetArrayElementAtIndex(0), KNIGHT, KNIGHTS_KEY);
            Author(list.GetArrayElementAtIndex(1), MAGE,   MAGES_KEY);
            Author(list.GetArrayElementAtIndex(2), SHADOW, string.Empty);

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        internal ICharacterDatabase Database => m_Database;

        /// <summary>Those with a name for the player to read.</summary>
        internal CharacterDefinition[] Named => new[] { m_Database.Characters[0], m_Database.Characters[1] };

        internal void Destroy()
        {
            Object.DestroyImmediate(m_Database);
        }

        private static void Author(SerializedProperty character, string name, string nameKey)
        {
            character.FindPropertyRelative(CharacterDefinition.NAME).stringValue = name;
            character.FindPropertyRelative("m_NameKey").stringValue              = nameKey;
        }
    }
}
