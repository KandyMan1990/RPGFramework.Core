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
        /// <param name="map">The map its categories' arrays, and what its paragraphs are shown for, are in; null for a project with none.</param>
        internal static string[] Problems(CodexDatabaseAsset database, IVariableMap map, ISheetTexts texts)
        {
            List<string> problems = new List<string>();

            IReadOnlyList<CodexCategoryEntry> categories = database.Categories;
            IReadOnlyList<CodexEntry>         entries    = database.Entries;

            int[]    counts = new int[categories.Count];
            string[] bools  = map == null ? Array.Empty<string>() : VariableNames.Of(map, VariableWidth.Bool, false);

            for (int i = 0; i < categories.Count; i++)
            {
                counts[i] = AddCategoryProblems(problems, categories, i, map, texts);
            }

            for (int i = 0; i < entries.Count; i++)
            {
                AddEntryProblems(problems, categories, counts, entries, i, bools, texts);
            }

            return problems.ToArray();
        }

        /// <summary>
        /// Everything the file holds but the pictures' pixels: the sheets, the categories, where each entry's picture and
        /// each of the paragraphs' came from, and the entries. Two files with the same description were written from the
        /// same codex and pictures.
        /// </summary>
        internal static byte[] Describe(CodexDatabaseAsset database, IIconEncoder icons, ISheetTexts texts)
        {
            return Describe(database.Categories, database.Entries, icons, texts);
        }

        /// <summary>The file a player reads: the description, then each entry's picture and each of the paragraphs'.</summary>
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
            Sprite[] paragraphPictures = ParagraphPictures(entries);

            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);

            DatabaseExport.WriteSheetNames(writer, SheetNames(categories, entries, texts));
            WriteCategories(writer, categories);
            DatabaseExport.WriteIcons(writer, EntryNames(entries), Pictures(entries), icons);

            // A paragraph names its picture by its place, so these have no names.
            DatabaseExport.WriteIcons(writer, new ulong[paragraphPictures.Length], paragraphPictures, icons);

            writer.Write(entries.Count);

            for (int i = 0; i < entries.Count; i++)
            {
                WriteEntry(writer, entries, i, paragraphPictures);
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
            DatabaseExport.WriteIconImages(writer, ParagraphPictures(entries), icons);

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

            if (!IsStateArray(array))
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

            AddReadInProblems(problems, categories, index, map, array.Count);

            return array.Count;
        }

        // The array the states its entries were read in are kept in, an element each as in the states' own, which a category
        // may leave out. No other category may keep anything in it, nor this one its states.
        private static void AddReadInProblems(List<string> problems, IReadOnlyList<CodexCategoryEntry> categories, int index, IVariableMap map, int states)
        {
            string name   = categories[index].Name;
            string readIn = categories[index].ReadIn;

            if (string.IsNullOrEmpty(readIn))
            {
                return;
            }

            if (!map.TryGetVariable(readIn, out VariableDefinition array))
            {
                problems.Add($"{name}'s Read In '{readIn}' is not in the variable map");
                return;
            }

            if (!IsStateArray(array))
            {
                problems.Add($"{name}'s Read In '{readIn}' is not a Persistent Byte array");
                return;
            }

            if (array.Count < states)
            {
                problems.Add($"{name}'s Read In '{readIn}' has {array.Count} elements, where {categories[index].Array} has {states}: give it as many");
            }

            for (int i = 0; i < categories.Count; i++)
            {
                if (categories[i].Array == readIn)
                {
                    problems.Add($"{name}'s Read In '{readIn}' is where {categories[i].Name} keeps its entries' states");
                }

                if (i < index && categories[i].ReadIn == readIn)
                {
                    problems.Add($"{categories[i].Name} and {name} both keep what has been read in {readIn}");
                }
            }
        }

        private static bool IsStateArray(VariableDefinition array)
        {
            return array.Bank == MemoryBank.Persistent && array.Width == VariableWidth.Byte && !array.IsRecord && array.Count > 1;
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

        private static void AddEntryProblems(List<string> problems, IReadOnlyList<CodexCategoryEntry> categories, int[] counts, IReadOnlyList<CodexEntry> entries, int index,
                                             IReadOnlyList<string> bools, ISheetTexts texts)
        {
            CodexEntry entry = entries[index];
            string     name  = entry.Name;

            if (!DatabaseExport.AddNameProblem(problems, "Entry", "Entries", name, index, IndexOfEntry(entries, name)))
            {
                return;
            }

            if (IndexOfCategory(categories, name) >= 0)
            {
                problems.Add($"{name} is the name of both an entry and a category, where opening the codex at {name} could mean either");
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

            for (int i = 0; i < entry.Paragraphs.Count; i++)
            {
                AddParagraphProblems(problems, entries, entry, i, bools, texts);
            }
        }

        // A link's own text may be left out, as it then shows the title every entry must have.
        private static void AddParagraphProblems(List<string> problems, IReadOnlyList<CodexEntry> entries, CodexEntry entry, int index, IReadOnlyList<string> bools,
                                                 ISheetTexts texts)
        {
            CodexParagraphEntry paragraph = entry.Paragraphs[index];
            string              label     = $"{entry.Name}'s paragraph {index + 1}";
            bool                leads     = !string.IsNullOrEmpty(paragraph.LeadsTo);

            if (string.IsNullOrEmpty(paragraph.TextKey) && !leads && paragraph.Picture == null)
            {
                problems.Add($"{label} has nothing to show: no text, no picture and no entry it leads to");
            }

            DatabaseExport.AddMarkupKeyProblem(problems, entry.Name, $"paragraph {index + 1}'s key", paragraph.TextKey, texts);

            if (paragraph.LeadsTo == entry.Name)
            {
                problems.Add($"{label} leads to {entry.Name} itself");
            }
            else if (leads && IndexOfEntry(entries, paragraph.LeadsTo) < 0)
            {
                problems.Add($"{label} leads to '{paragraph.LeadsTo}', which is not an entry of the codex");
            }

            if (paragraph.From > paragraph.To)
            {
                problems.Add($"{label} shows from state {paragraph.From} to {paragraph.To}, which is none");
            }

            DatabaseExport.AddShownWhenProblems(problems, label, paragraph.ShownWhen, bools);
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

        // Each category's name hash, its two arrays' names, and its states' keys' hashes up to the last it names.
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
                writer.Write(category.ReadIn ?? string.Empty);
                writer.Write((byte)named);

                for (int j = 0; j < named; j++)
                {
                    writer.Write(DatabaseExport.HashOrNone(keys[j]));
                }
            }
        }

        private static void WriteEntry(BinaryWriter writer, IReadOnlyList<CodexEntry> entries, int index, Sprite[] paragraphPictures)
        {
            CodexEntry                         entry      = entries[index];
            IReadOnlyList<CodexParagraphEntry> paragraphs = entry.Paragraphs;

            writer.Write(DatabaseExport.HashOrNone(entry.Name));
            writer.Write(DatabaseExport.HashOrNone(entry.Category));
            writer.Write(DatabaseExport.HashOrNone(entry.TitleKey));
            writer.Write((ushort)entry.Element);
            writer.Write((byte)entry.ListedFrom);
            writer.Write((ushort)paragraphs.Count);

            for (int i = 0; i < paragraphs.Count; i++)
            {
                CodexParagraphEntry paragraph = paragraphs[i];

                writer.Write(DatabaseExport.HashOrNone(TextKeyOf(entries, paragraph)));
                writer.Write(DatabaseExport.HashOrNone(paragraph.LeadsTo));
                writer.Write(paragraph.Picture == null ? CodexParagraph.NO_PICTURE : (ushort)Array.IndexOf(paragraphPictures, paragraph.Picture));
                writer.Write((byte)paragraph.From);
                writer.Write((byte)paragraph.To);
                DatabaseExport.WriteShownWhen(writer, paragraph.ShownWhen);
            }
        }

        // Its own, or for a link with none the title of the entry it leads to.
        private static string TextKeyOf(IReadOnlyList<CodexEntry> entries, CodexParagraphEntry paragraph)
        {
            if (!string.IsNullOrEmpty(paragraph.TextKey) || string.IsNullOrEmpty(paragraph.LeadsTo))
            {
                return paragraph.TextKey;
            }

            int target = IndexOfEntry(entries, paragraph.LeadsTo);

            return target < 0 ? null : entries[target].TitleKey;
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

        // Each picture any paragraph shows, once however many show it.
        private static Sprite[] ParagraphPictures(IReadOnlyList<CodexEntry> entries)
        {
            List<Sprite> pictures = new List<Sprite>();

            for (int i = 0; i < entries.Count; i++)
            {
                IReadOnlyList<CodexParagraphEntry> paragraphs = entries[i].Paragraphs;

                for (int j = 0; j < paragraphs.Count; j++)
                {
                    Sprite picture = paragraphs[j].Picture;

                    if (picture != null && !pictures.Contains(picture))
                    {
                        pictures.Add(picture);
                    }
                }
            }

            return pictures.ToArray();
        }
    }
}
