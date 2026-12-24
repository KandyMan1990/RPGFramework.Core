using System;
using System.Collections.Generic;
using System.IO;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor.Dialogue;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Writes the project's codex to the file a player reads (<see cref="CodexFile" />), and tells whether the file on disk
    /// holds the codex as it is now, which the build check refuses it for not doing.
    /// </summary>
    internal static class CodexExport
    {
        internal const string FILE_PATH = "Assets/StreamingAssets/" + CodexFile.FILE_NAME;
        internal const string TITLE     = "Codex Database";

        /// <summary>The paths of the project's codex databases, of which there should be one.</summary>
        internal static string[] ProjectDatabasePaths()
        {
            return DatabaseExport.ProjectDatabasePaths<CodexDatabaseAsset>();
        }

        /// <summary>What stops the codex being exported, its arrays checked against the project's variable map.</summary>
        internal static string[] ProjectProblems(CodexDatabaseAsset database)
        {
            return Problems(database, ProjectMap(), new MenuTextValidator());
        }

        /// <summary>What stops the codex being exported; empty when nothing does.</summary>
        /// <param name="database">The codex.</param>
        /// <param name="map">The map its categories' arrays are in; null for a project with none.</param>
        internal static string[] Problems(CodexDatabaseAsset database, IVariableMap map, ISheetTexts texts)
        {
            List<string> problems = new List<string>();

            IReadOnlyList<CodexCategoryEntry> categories = database.Categories;
            IReadOnlyList<CodexEntry>         entries    = database.Entries;

            int[] counts = new int[categories.Count];

            for (int i = 0; i < categories.Count; i++)
            {
                counts[i] = AddCategoryProblems(problems, categories, i, map, texts);
            }

            for (int i = 0; i < entries.Count; i++)
            {
                AddEntryProblems(problems, categories, counts, entries, i, texts);
            }

            return problems.ToArray();
        }

        /// <summary>
        /// Everything the file holds but the pictures' pixels: the sheets, the categories, where each picture came from,
        /// and the entries. Two files with the same description were written from the same codex and pictures.
        /// </summary>
        internal static byte[] Describe(CodexDatabaseAsset database, IIconEncoder icons, ISheetTexts texts)
        {
            return Describe(database.Categories, database.Entries, icons, texts);
        }

        /// <summary>The file a player reads: the description, then each entry's picture.</summary>
        internal static byte[] Write(CodexDatabaseAsset database, IIconEncoder icons, ISheetTexts texts)
        {
            return Write(database.Categories, database.Entries, icons, texts);
        }

        /// <summary>
        /// The file a project with no Codex Database ships: a codex holding nothing, so whatever reads the codex, as every
        /// battle does, finds no entry rather than no file, and a missing file still means one not exported.
        /// </summary>
        internal static byte[] WriteEmpty(IIconEncoder icons)
        {
            return Write(Array.Empty<CodexCategoryEntry>(), Array.Empty<CodexEntry>(), icons, new MenuTextValidator());
        }

        private static byte[] Describe(IReadOnlyList<CodexCategoryEntry> categories, IReadOnlyList<CodexEntry> entries, IIconEncoder icons, ISheetTexts texts)
        {
            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);

            DatabaseExport.WriteSheetNames(writer, SheetNames(categories, entries, texts));
            WriteCategories(writer, categories);
            DatabaseExport.WriteIcons(writer, EntryNames(entries), Pictures(entries), icons);

            writer.Write(entries.Count);

            for (int i = 0; i < entries.Count; i++)
            {
                WriteEntry(writer, entries[i]);
            }

            writer.Flush();

            return stream.ToArray();
        }

        private static byte[] Write(IReadOnlyList<CodexCategoryEntry> categories, IReadOnlyList<CodexEntry> entries, IIconEncoder icons, ISheetTexts texts)
        {
            byte[] description = Describe(categories, entries, icons, texts);

            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);

            DatabaseExport.WriteHeader(writer, CodexFile.VERSION, description);
            DatabaseExport.WriteIconImages(writer, Pictures(entries), icons);

            writer.Flush();

            return stream.ToArray();
        }

        /// <summary>Whether a file was written from the codex and its pictures as they are now, by this version.</summary>
        internal static bool IsCurrent(byte[] file, CodexDatabaseAsset database, IIconEncoder icons, ISheetTexts texts)
        {
            return DatabaseExport.IsCurrent(file, CodexFile.VERSION, Describe(database, icons, texts));
        }

        /// <summary>Whether the project's file holds the codex as it is now.</summary>
        internal static bool IsExported(CodexDatabaseAsset database)
        {
            if (!File.Exists(FILE_PATH))
            {
                return false;
            }

            byte[] file = File.ReadAllBytes(FILE_PATH);

            return IsCurrent(file, database, new IconEncoder(), new MenuTextValidator());
        }

        /// <summary>Writes the project's file, only when what it holds would change; true when it was written.</summary>
        internal static bool Export(CodexDatabaseAsset database)
        {
            byte[] file = Write(database, new IconEncoder(), new MenuTextValidator());

            return DatabaseExport.WriteIfChanged(FILE_PATH, file);
        }

        /// <summary>Whether the project's file holds the empty codex, as a project with no Codex Database ships.</summary>
        internal static bool IsEmptyExported()
        {
            if (!File.Exists(FILE_PATH))
            {
                return false;
            }

            byte[] file  = File.ReadAllBytes(FILE_PATH);
            byte[] empty = Describe(Array.Empty<CodexCategoryEntry>(), Array.Empty<CodexEntry>(), new IconEncoder(), new MenuTextValidator());

            return DatabaseExport.IsCurrent(file, CodexFile.VERSION, empty);
        }

        /// <summary>Writes the empty codex to the project's file, only where it holds something else; true when it was written.</summary>
        internal static bool ExportEmpty()
        {
            byte[] file = WriteEmpty(new IconEncoder());

            return DatabaseExport.WriteIfChanged(FILE_PATH, file);
        }

        /// <summary>Where the category of this name comes in the list; -1 for none.</summary>
        internal static int IndexOfCategory(IReadOnlyList<CodexCategoryEntry> categories, string name)
        {
            for (int i = 0; i < categories.Count; i++)
            {
                if (categories[i].Name == name)
                {
                    return i;
                }
            }

            return -1;
        }

        // The first map's, as a project holds one.
        private static IVariableMap ProjectMap()
        {
            string[] guids = AssetDatabase.FindAssets("t:" + nameof(VariableMapAsset));

            return guids.Length == 0 ? null : AssetDatabase.LoadAssetAtPath<VariableMapAsset>(AssetDatabase.GUIDToAssetPath(guids[0]));
        }

        /// <returns>How many elements the category's array has; 0 where it names none the map holds.</returns>
        private static int AddCategoryProblems(List<string> problems, IReadOnlyList<CodexCategoryEntry> categories, int index, IVariableMap map, ISheetTexts texts)
        {
            CodexCategoryEntry category = categories[index];
            string             name     = category.Name;

            if (!DatabaseExport.AddNameProblem(problems, "Category", "Categories", name, index, IndexOfCategory(categories, name)))
            {
                return 0;
            }

            AddStateKeyProblems(problems, category, texts);

            if (string.IsNullOrEmpty(category.Array))
            {
                problems.Add($"{name} names no array to keep its entries' states in");
                return 0;
            }

            if (map == null || !map.TryGetVariable(category.Array, out VariableDefinition array))
            {
                problems.Add($"{name}'s array '{category.Array}' is not in the variable map");
                return 0;
            }

            if (array.Bank != MemoryBank.Persistent || array.Width != VariableWidth.Byte || array.IsRecord || array.Count < 2)
            {
                problems.Add($"{name}'s array '{category.Array}' is not a Persistent Byte array");
                return 0;
            }

            for (int i = 0; i < index; i++)
            {
                if (categories[i].Array == category.Array)
                {
                    problems.Add($"{categories[i].Name} and {name} both keep their entries' states in {category.Array}");
                    break;
                }
            }

            return array.Count;
        }

        private static void AddStateKeyProblems(List<string> problems, CodexCategoryEntry category, ISheetTexts texts)
        {
            IReadOnlyList<string> keys = category.StateKeys;
            int                   last = LastNamedState(keys);

            for (int i = 0; i < keys.Count; i++)
            {
                if (i < last && string.IsNullOrEmpty(keys[i]))
                {
                    problems.Add($"{category.Name}'s state {i + 1} has no name, where a later state has one");
                }

                DatabaseExport.AddKeyProblem(problems, category.Name, $"state {i + 1}'s key", keys[i], texts);
            }

            if (keys.Count > byte.MaxValue)
            {
                problems.Add($"{category.Name} names {keys.Count} states, where an entry has at most {byte.MaxValue}");
            }
        }

        private static void AddEntryProblems(List<string> problems, IReadOnlyList<CodexCategoryEntry> categories, int[] counts, IReadOnlyList<CodexEntry> entries, int index, ISheetTexts texts)
        {
            CodexEntry entry = entries[index];
            string     name  = entry.Name;

            if (!DatabaseExport.AddNameProblem(problems, "Entry", "Entries", name, index, IndexOfEntry(entries, name)))
            {
                return;
            }

            AddPlaceProblems(problems, categories, counts, entries, index);

            if (entry.ListedFrom < 1 || entry.ListedFrom > byte.MaxValue)
            {
                problems.Add($"{name} is listed from state {entry.ListedFrom}, where a state is 1 to {byte.MaxValue}");
            }

            if (string.IsNullOrEmpty(entry.TitleKey))
            {
                problems.Add($"{name} has no title");
            }

            DatabaseExport.AddKeyProblem(problems, name, "title key", entry.TitleKey, texts);

            IReadOnlyList<CodexParagraphEntry> paragraphs = entry.Paragraphs;

            for (int i = 0; i < paragraphs.Count; i++)
            {
                CodexParagraphEntry paragraph = paragraphs[i];

                if (string.IsNullOrEmpty(paragraph.TextKey))
                {
                    problems.Add($"{name}'s paragraph {i + 1} has no text");
                }

                DatabaseExport.AddMarkupKeyProblem(problems, name, $"paragraph {i + 1}'s key", paragraph.TextKey, texts);

                if (paragraph.From > paragraph.To)
                {
                    problems.Add($"{name}'s paragraph {i + 1} shows from state {paragraph.From} to {paragraph.To}, which is none");
                }
            }
        }

        // Each entry's category, and the element of its array it keeps its state in, which no other entry may share.
        private static void AddPlaceProblems(List<string> problems, IReadOnlyList<CodexCategoryEntry> categories, int[] counts, IReadOnlyList<CodexEntry> entries, int index)
        {
            CodexEntry entry    = entries[index];
            string     name     = entry.Name;
            int        category = IndexOfCategory(categories, entry.Category);

            if (string.IsNullOrEmpty(entry.Category))
            {
                problems.Add($"{name} has no category");
                return;
            }

            if (category < 0)
            {
                problems.Add($"{name}'s category '{entry.Category}' is not one the codex declares");
                return;
            }

            if (entry.Element < 0)
            {
                problems.Add($"{name} keeps its state in no element of {entry.Category}'s array: choose its category again");
                return;
            }

            if (counts[category] > 0 && entry.Element >= counts[category])
            {
                problems.Add($"{name} keeps its state in element {entry.Element} of {categories[category].Array}, which has {counts[category]}: give the array more");
            }

            for (int i = 0; i < index; i++)
            {
                if (entries[i].Category == entry.Category && entries[i].Element == entry.Element)
                {
                    problems.Add($"{entries[i].Name} and {name} both keep their states in element {entry.Element} of {categories[category].Array}");
                    return;
                }
            }
        }

        private static int LastNamedState(IReadOnlyList<string> keys)
        {
            for (int i = keys.Count - 1; i >= 0; i--)
            {
                if (!string.IsNullOrEmpty(keys[i]))
                {
                    return i;
                }
            }

            return -1;
        }

        private static int IndexOfEntry(IReadOnlyList<CodexEntry> entries, string name)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].Name == name)
                {
                    return i;
                }
            }

            return -1;
        }

        private static List<string> SheetNames(IReadOnlyList<CodexCategoryEntry> categories, IReadOnlyList<CodexEntry> entries, ISheetTexts texts)
        {
            List<string> sheets = new List<string>();

            for (int i = 0; i < categories.Count; i++)
            {
                IReadOnlyList<string> keys = categories[i].StateKeys;

                for (int j = 0; j < keys.Count; j++)
                {
                    DatabaseExport.AddSheet(sheets, keys[j]);
                }
            }

            for (int i = 0; i < entries.Count; i++)
            {
                IReadOnlyList<CodexParagraphEntry> paragraphs = entries[i].Paragraphs;

                DatabaseExport.AddSheet(sheets, entries[i].TitleKey);

                for (int j = 0; j < paragraphs.Count; j++)
                {
                    DatabaseExport.AddMarkupSheets(sheets, paragraphs[j].TextKey, texts);
                }
            }

            return sheets;
        }

        // Each category's name hash, its array's name, and its states' keys' hashes up to the last it names.
        private static void WriteCategories(BinaryWriter writer, IReadOnlyList<CodexCategoryEntry> categories)
        {
            writer.Write((ushort)categories.Count);

            for (int i = 0; i < categories.Count; i++)
            {
                CodexCategoryEntry    category = categories[i];
                IReadOnlyList<string> keys     = category.StateKeys;
                int                   named    = LastNamedState(keys) + 1;

                writer.Write(DatabaseExport.HashOrNone(category.Name));
                writer.Write(category.Array ?? string.Empty);
                writer.Write((byte)named);

                for (int j = 0; j < named; j++)
                {
                    writer.Write(DatabaseExport.HashOrNone(keys[j]));
                }
            }
        }

        private static void WriteEntry(BinaryWriter writer, CodexEntry entry)
        {
            IReadOnlyList<CodexParagraphEntry> paragraphs = entry.Paragraphs;

            writer.Write(DatabaseExport.HashOrNone(entry.Name));
            writer.Write(DatabaseExport.HashOrNone(entry.Category));
            writer.Write(DatabaseExport.HashOrNone(entry.TitleKey));
            writer.Write((ushort)entry.Element);
            writer.Write((byte)entry.ListedFrom);
            writer.Write((ushort)paragraphs.Count);

            for (int i = 0; i < paragraphs.Count; i++)
            {
                writer.Write(DatabaseExport.HashOrNone(paragraphs[i].TextKey));
                writer.Write((byte)paragraphs[i].From);
                writer.Write((byte)paragraphs[i].To);
            }
        }

        private static ulong[] EntryNames(IReadOnlyList<CodexEntry> entries)
        {
            ulong[] names = new ulong[entries.Count];

            for (int i = 0; i < entries.Count; i++)
            {
                names[i] = DatabaseExport.HashOrNone(entries[i].Name);
            }

            return names;
        }

        private static Sprite[] Pictures(IReadOnlyList<CodexEntry> entries)
        {
            Sprite[] pictures = new Sprite[entries.Count];

            for (int i = 0; i < entries.Count; i++)
            {
                pictures[i] = entries[i].Picture;
            }

            return pictures;
        }
    }
}
