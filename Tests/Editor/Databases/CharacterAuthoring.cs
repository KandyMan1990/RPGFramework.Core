using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>Character databases written as an author writes them, through the asset's serialized properties, and read as Core reads them.</summary>
    internal static class CharacterAuthoring
    {
        internal const string LOCATION = "StreamingAssets/Characters.bin";

        internal static CharacterDatabaseAsset Empty() => ScriptableObject.CreateInstance<CharacterDatabaseAsset>();

        /// <summary>Adds a character: its name's key and its class each empty for none, and its portrait null for none.</summary>
        internal static void Add(CharacterDatabaseAsset database, string name, string nameKey, string className, Sprite portrait)
        {
            SerializedObject   asset      = new SerializedObject(database);
            SerializedProperty characters = asset.FindProperty(CharacterDatabaseAsset.CHARACTERS);

            characters.arraySize++;

            SerializedProperty character = characters.GetArrayElementAtIndex(characters.arraySize - 1);

            character.FindPropertyRelative(CharacterEntry.NAME).stringValue              = name;
            character.FindPropertyRelative(CharacterEntry.NAME_KEY).stringValue          = nameKey;
            character.FindPropertyRelative(CharacterEntry.CLASS).stringValue             = className;
            character.FindPropertyRelative(CharacterEntry.PORTRAIT).objectReferenceValue = portrait;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>The database exported and read back, nothing holding its portraits.</summary>
        internal static ICharacterDatabase Load(CharacterDatabaseAsset database)
        {
            FakeStreamingAssetLoader file = new FakeStreamingAssetLoader(CharacterExport.Write(database, new FakeIconEncoder(1)));

            return Load(file, new CharacterPortraits(file, LOCATION));
        }

        /// <summary>The characters a file holds, finding their portraits among those given.</summary>
        internal static ICharacterDatabase Load(FakeStreamingAssetLoader file, CharacterPortraits portraits)
        {
            CharacterDatabase        characters = new CharacterDatabase(file, LOCATION, portraits);
            ICharacterDatabaseLoader loader     = characters;

            loader.LoadAsync().GetAwaiter().GetResult();

            return characters;
        }
    }
}
