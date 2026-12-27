using System.Collections.Generic;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Tests.Tooling;
using RPGFramework.Hashing;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Codex
{
    /// <summary>
    /// Codex databases written as an author writes them, through the asset's serialized properties. The usual one has a
    /// Journal, Quests named Started, Done and Failed, and a Bestiary; an Arrival page; an OldLetter quest, a paragraph
    /// for each of its states; and a Slime, listed once met and its habits shown once beaten.
    /// </summary>
    internal static class CodexAuthoring
    {
        internal const string JOURNAL  = "Journal";
        internal const string QUESTS   = "Quests";
        internal const string BESTIARY = "Bestiary";

        internal const string JOURNAL_ARRAY  = "CodexJournal";
        internal const string QUESTS_ARRAY   = "CodexQuests";
        internal const string BESTIARY_ARRAY = "CodexBestiary";
        internal const string QUESTS_READ    = "CodexQuestsRead";

        internal const string STARTED = "Quests/Started";
        internal const string DONE    = "Quests/Done";
        internal const string FAILED  = "Quests/Failed";

        internal const string ARRIVAL    = "Arrival";
        internal const string OLD_LETTER = "OldLetter";
        internal const string SLIME      = "Slime";

        internal const string OLD_LETTER_STARTED = "Quests/OldLetterStarted";
        internal const string OLD_LETTER_DONE    = "Quests/OldLetterDone";
        internal const string OLD_LETTER_FAILED  = "Quests/OldLetterFailed";
        internal const string SLIME_TEXT         = "Bestiary/SlimeText";
        internal const string SLIME_BEATEN       = "Bestiary/SlimeBeaten";

        internal const int JOURNAL_OFFSET  = 0;
        internal const int QUESTS_OFFSET   = 8;
        internal const int BESTIARY_OFFSET = 16;
        internal const int READ_OFFSET     = 24;
        internal const int ARRAY_COUNT     = 8;

        internal const int SLIME_ELEMENT = 3;

        internal static CodexDatabaseAsset Usual()
        {
            CodexDatabaseAsset database = ScriptableObject.CreateInstance<CodexDatabaseAsset>();

            AddCategory(database, JOURNAL, JOURNAL_ARRAY);
            AddCategory(database, QUESTS, QUESTS_ARRAY, STARTED, DONE, FAILED);
            AddCategory(database, BESTIARY, BESTIARY_ARRAY);

            AddEntry(database, ARRIVAL, JOURNAL, 0, 1);
            AddParagraph(database, ARRIVAL, "Journal/ArrivalText", 0, 0);

            AddEntry(database, OLD_LETTER, QUESTS, 0, 1);
            AddParagraph(database, OLD_LETTER, OLD_LETTER_STARTED, 1, 1);
            AddParagraph(database, OLD_LETTER, OLD_LETTER_DONE, 2, 2);
            AddParagraph(database, OLD_LETTER, OLD_LETTER_FAILED, 3, 3);

            AddEntry(database, SLIME, BESTIARY, SLIME_ELEMENT, 1);
            AddParagraph(database, SLIME, SLIME_TEXT, 0, 0);
            AddParagraph(database, SLIME, SLIME_BEATEN, 2, 0);

            return database;
        }

        /// <summary>The usual codex, its Quests keeping what has been read.</summary>
        internal static CodexDatabaseAsset KeepingWhatIsRead()
        {
            CodexDatabaseAsset database = Usual();

            SetCategoryString(database, QUESTS, CodexCategoryEntry.READ_IN, QUESTS_READ);

            return database;
        }

        /// <summary>The usual codex's arrays, and one for what has been read, as the project's variable map would hold them.</summary>
        internal static TestVariableMap Map()
        {
            return new TestVariableMap().Add(JOURNAL_ARRAY,  MemoryBank.Persistent, VariableWidth.Byte, JOURNAL_OFFSET,  0, ARRAY_COUNT)
                                        .Add(QUESTS_ARRAY,   MemoryBank.Persistent, VariableWidth.Byte, QUESTS_OFFSET,   0, ARRAY_COUNT)
                                        .Add(BESTIARY_ARRAY, MemoryBank.Persistent, VariableWidth.Byte, BESTIARY_OFFSET, 0, ARRAY_COUNT)
                                        .Add(QUESTS_READ,    MemoryBank.Persistent, VariableWidth.Byte, READ_OFFSET,     0, ARRAY_COUNT);
        }

        /// <summary>The usual codex as a player reads it, its pictures from the one encoder.</summary>
        internal static ICodexDatabase Exported(CodexDatabaseAsset asset)
        {
            byte[] file = CodexExport.Write(asset, new Databases.FakeIconEncoder(1), new EveryKey());

            return CodexFile.Read(file);
        }

        internal static CodexEntryDefinition Entry(ICodexDatabase database, string name)
        {
            ulong                               hash    = Fnv1a64.Hash(name);
            IReadOnlyList<CodexEntryDefinition> entries = database.Entries;

            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].Entry == hash)
                {
                    return entries[i];
                }
            }

            return null;
        }

        internal static void AddCategory(CodexDatabaseAsset database, string name, string array, params string[] stateKeys)
        {
            SerializedObject   asset      = new SerializedObject(database);
            SerializedProperty categories = asset.FindProperty(CodexDatabaseAsset.CATEGORIES);

            categories.InsertArrayElementAtIndex(categories.arraySize);

            SerializedProperty category = categories.GetArrayElementAtIndex(categories.arraySize - 1);
            SerializedProperty keys     = category.FindPropertyRelative(CodexCategoryEntry.STATE_KEYS);

            category.FindPropertyRelative(CodexCategoryEntry.NAME).stringValue  = name;
            category.FindPropertyRelative(CodexCategoryEntry.ARRAY).stringValue = array;
            category.FindPropertyRelative(CodexCategoryEntry.READ_IN).stringValue   = string.Empty;
            category.FindPropertyRelative(CodexCategoryEntry.NEXT_ELEMENT).intValue = 0;
            keys.arraySize = stateKeys.Length;

            for (int i = 0; i < stateKeys.Length; i++)
            {
                keys.GetArrayElementAtIndex(i).stringValue = stateKeys[i];
            }

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>An entry of a category, its state in an element given here, its title its category's sheet and its name.</summary>
        internal static void AddEntry(CodexDatabaseAsset database, string name, string category, int element, int listedFrom)
        {
            SerializedObject   asset   = new SerializedObject(database);
            SerializedProperty entries = asset.FindProperty(CodexDatabaseAsset.ENTRIES);

            entries.InsertArrayElementAtIndex(entries.arraySize);

            SerializedProperty entry = entries.GetArrayElementAtIndex(entries.arraySize - 1);

            entry.FindPropertyRelative(CodexEntry.NAME).stringValue      = name;
            entry.FindPropertyRelative(CodexEntry.CATEGORY).stringValue  = category;
            entry.FindPropertyRelative(CodexEntry.ELEMENT).intValue      = element;
            entry.FindPropertyRelative(CodexEntry.TITLE_KEY).stringValue = category + "/" + name;
            entry.FindPropertyRelative(CodexEntry.LISTED_FROM).intValue  = listedFrom;
            entry.FindPropertyRelative(CodexEntry.PARAGRAPHS).arraySize  = 0;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>A paragraph at the end of an entry's, shown from one state to another, 0 for either left as it is by default.</summary>
        internal static void AddParagraph(CodexDatabaseAsset database, string entryName, string textKey, int from, int to)
        {
            SerializedObject   asset      = new SerializedObject(database);
            SerializedProperty paragraphs = EntryProperty(asset, entryName).FindPropertyRelative(CodexEntry.PARAGRAPHS);

            paragraphs.InsertArrayElementAtIndex(paragraphs.arraySize);

            SerializedProperty paragraph = paragraphs.GetArrayElementAtIndex(paragraphs.arraySize - 1);

            paragraph.FindPropertyRelative(CodexParagraphEntry.TEXT_KEY).stringValue = textKey;
            paragraph.FindPropertyRelative(CodexParagraphEntry.FROM).intValue        = from;
            paragraph.FindPropertyRelative(CodexParagraphEntry.TO).intValue          = to;

            // A new element is a copy of the one before it.
            paragraph.FindPropertyRelative(CodexParagraphEntry.LEADS_TO).stringValue         = string.Empty;
            paragraph.FindPropertyRelative(CodexParagraphEntry.PICTURE).objectReferenceValue = null;
            paragraph.FindPropertyRelative(CodexParagraphEntry.SHOWN_WHEN).arraySize         = 0;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>A paragraph at the end of an entry's that leads to another, its text empty for the other's title.</summary>
        internal static void AddLink(CodexDatabaseAsset database, string entryName, string textKey, string leadsTo)
        {
            AddParagraph(database, entryName, textKey, 0, 0);
            SetLastParagraph(database, entryName, CodexParagraphEntry.LEADS_TO, property => property.stringValue = leadsTo);
        }

        /// <summary>A paragraph at the end of an entry's that shows a picture, with a text or, given none, alone.</summary>
        internal static void AddPicture(CodexDatabaseAsset database, string entryName, string textKey, Sprite picture)
        {
            AddParagraph(database, entryName, textKey, 0, 0);
            SetLastParagraph(database, entryName, CodexParagraphEntry.PICTURE, property => property.objectReferenceValue = picture);
        }

        /// <summary>The variables an entry's last paragraph is shown for.</summary>
        internal static void SetShownWhen(CodexDatabaseAsset database, string entryName, params string[] variables)
        {
            SetLastParagraph(database, entryName, CodexParagraphEntry.SHOWN_WHEN, property =>
            {
                property.arraySize = variables.Length;

                for (int i = 0; i < variables.Length; i++)
                {
                    property.GetArrayElementAtIndex(i).stringValue = variables[i];
                }
            });
        }

        internal static void SetPicture(CodexDatabaseAsset database, string entryName, Sprite picture)
        {
            SetEntryField(database, entryName, CodexEntry.PICTURE, property => property.objectReferenceValue = picture);
        }

        internal static void SetEntryString(CodexDatabaseAsset database, string entryName, string field, string value)
        {
            SetEntryField(database, entryName, field, property => property.stringValue = value);
        }

        internal static void SetEntryInt(CodexDatabaseAsset database, string entryName, string field, int value)
        {
            SetEntryField(database, entryName, field, property => property.intValue = value);
        }

        internal static void SetCategoryArray(CodexDatabaseAsset database, string categoryName, string array)
        {
            SetCategoryString(database, categoryName, CodexCategoryEntry.ARRAY, array);
        }

        internal static void SetCategoryString(CodexDatabaseAsset database, string categoryName, string field, string value)
        {
            SerializedObject   asset      = new SerializedObject(database);
            SerializedProperty categories = asset.FindProperty(CodexDatabaseAsset.CATEGORIES);

            for (int i = 0; i < categories.arraySize; i++)
            {
                SerializedProperty category = categories.GetArrayElementAtIndex(i);

                if (category.FindPropertyRelative(CodexCategoryEntry.NAME).stringValue == categoryName)
                {
                    category.FindPropertyRelative(field).stringValue = value;
                }
            }

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetEntryField(CodexDatabaseAsset database, string entryName, string field, System.Action<SerializedProperty> set)
        {
            SerializedObject asset = new SerializedObject(database);

            set(EntryProperty(asset, entryName).FindPropertyRelative(field));

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetLastParagraph(CodexDatabaseAsset database, string entryName, string field, System.Action<SerializedProperty> set)
        {
            SetEntryField(database, entryName, CodexEntry.PARAGRAPHS, paragraphs => set(paragraphs.GetArrayElementAtIndex(paragraphs.arraySize - 1).FindPropertyRelative(field)));
        }

        private static SerializedProperty EntryProperty(SerializedObject asset, string name)
        {
            SerializedProperty entries = asset.FindProperty(CodexDatabaseAsset.ENTRIES);

            for (int i = 0; i < entries.arraySize; i++)
            {
                SerializedProperty entry = entries.GetArrayElementAtIndex(i);

                if (entry.FindPropertyRelative(CodexEntry.NAME).stringValue == name)
                {
                    return entry;
                }
            }

            return null;
        }
    }
}
