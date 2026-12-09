using System;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Transitions;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>
    /// Transitions saved in a folder of the tests' own, deleted after each test, and a transition database held in memory
    /// listing them, with its list.
    /// </summary>
    internal static class TestTransitions
    {
        internal const string FOLDER = "Assets/RPG Framework Core Tests";

        private const string PARENT = "Assets";
        private const string NAME   = "RPG Framework Core Tests";

        internal static void MakeFolder()
        {
            if (!AssetDatabase.IsValidFolder(FOLDER))
            {
                AssetDatabase.CreateFolder(PARENT, NAME);
            }
        }

        internal static void DeleteFolder()
        {
            AssetDatabase.DeleteAsset(FOLDER);
        }

        internal static T Saved<T>(string name) where T : TransitionAsset
        {
            T transition = ScriptableObject.CreateInstance<T>();

            AssetDatabase.CreateAsset(transition, PathOf(name));

            return transition;
        }

        internal static string PathOf(string name) => $"{FOLDER}/{name}.asset";

        internal static SerializedObject Database(params TransitionAsset[] transitions)
        {
            SerializedObject   database = new SerializedObject(ScriptableObject.CreateInstance<TransitionDatabase>());
            SerializedProperty listed   = database.FindProperty(TransitionDatabase.TRANSITIONS);

            listed.arraySize = transitions.Length;

            for (int i = 0; i < transitions.Length; i++)
            {
                listed.GetArrayElementAtIndex(i).objectReferenceValue = transitions[i];
            }

            database.ApplyModifiedPropertiesWithoutUndo();

            return database;
        }

        internal static EntryListView List(SerializedObject database, IConfirmDialog dialog)
            => new EntryListView(new ListedAssets(database, TransitionDatabase.TRANSITIONS, string.Empty, new TransitionAssetFactory()), new FakeClipboard(), dialog);

        /// <summary>Where Add offers a type, by its name as the menu shows it.</summary>
        internal static int KindOf(string kind)
        {
            IListedAssetFactory factory = new TransitionAssetFactory();

            return Array.IndexOf(factory.Kinds, kind);
        }

        internal static int Count(SerializedObject database)
        {
            database.Update();

            return database.FindProperty(TransitionDatabase.TRANSITIONS).arraySize;
        }

        internal static TransitionAsset At(SerializedObject database, int index)
        {
            database.Update();

            return database.FindProperty(TransitionDatabase.TRANSITIONS).GetArrayElementAtIndex(index).objectReferenceValue as TransitionAsset;
        }
    }
}
