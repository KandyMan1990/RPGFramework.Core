using System;
using RPGFramework.Core.Editor;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>An item database held in memory, each item's kind its name and <c>Kind</c>, and a list of its items.</summary>
    internal static class TestItemEntries
    {
        internal const string NEW_NAME = "NewItem";

        internal static SerializedObject Database(params string[] names)
        {
            SerializedObject   database = new SerializedObject(ScriptableObject.CreateInstance<ItemDatabaseAsset>());
            SerializedProperty items    = database.FindProperty(ItemDatabaseAsset.ITEMS);

            items.arraySize = names.Length;

            for (int i = 0; i < names.Length; i++)
            {
                SerializedProperty item = items.GetArrayElementAtIndex(i);

                item.FindPropertyRelative(ItemEntry.NAME).stringValue = names[i];
                item.FindPropertyRelative(ItemEntry.KIND).stringValue = KindOf(names[i]);
            }

            database.ApplyModifiedPropertiesWithoutUndo();

            return database;
        }

        internal static EntryListView List(SerializedObject database, IClipboard clipboard, IConfirmDialog dialog, Func<string, string[]> namedBy)
            => new EntryListView(new SerializedEntries(database, ItemDatabaseAsset.ITEMS, ItemEntry.NAME, NEW_NAME, namedBy, null), clipboard, dialog);

        internal static string KindOf(string name) => name + "Kind";

        internal static int Count(SerializedObject database)
        {
            database.Update();

            return database.FindProperty(ItemDatabaseAsset.ITEMS).arraySize;
        }

        internal static string NameAt(SerializedObject database, int index) => Field(database, index, ItemEntry.NAME);

        internal static string KindAt(SerializedObject database, int index) => Field(database, index, ItemEntry.KIND);

        private static string Field(SerializedObject database, int index, string field)
        {
            database.Update();

            return database.FindProperty(ItemDatabaseAsset.ITEMS).GetArrayElementAtIndex(index).FindPropertyRelative(field).stringValue;
        }
    }
}
