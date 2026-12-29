using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Memory;
using RPGFramework.Hashing;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// What the status, item, spell, equipment, shop and codex databases' exports share (<see cref="DatabaseFile" />): finding
    /// the project's database, how many of something each roster record holds, the problems of names, keys, kinds, effects
    /// and what something is shown for, writing the sheets, the kinds and other icons, the effects and an entry's use of
    /// one, an entry's prices, what something is shown for, the header, and telling a current file from a stale one.
    /// </summary>
    internal static class DatabaseExport
    {
        private const string STREAMING_ASSETS = "Assets/StreamingAssets";
        private const string DESCRIPTION      = "description key";
        private const char   KEY_SEPARATOR    = '/';
        private const int    HEADER_SIZE      = sizeof(ushort) + sizeof(int);

        /// <summary>What stands for a roster field's count in a project whose variable map declares no such field.</summary>
        internal const int NO_ROSTER_FIELD = -1;

        /// <summary>The paths of the project's databases of this type, of which there should be one.</summary>
        internal static string[] ProjectDatabasePaths<T>() where T : ScriptableObject
        {
            string[] guids = AssetDatabase.FindAssets("t:" + typeof(T).Name);
            string[] paths = new string[guids.Length];

            for (int i = 0; i < guids.Length; i++)
            {
                paths[i] = AssetDatabase.GUIDToAssetPath(guids[i]);
            }

            return paths;
        }

        /// <summary>
        /// How many elements a field of the roster's records holds in the project's variable map, <see cref="NO_ROSTER_FIELD" />
        /// when no map declares it; the first map's, as a project holds one.
        /// </summary>
        internal static int RosterFieldCount(string field)
        {
            string[] guids = AssetDatabase.FindAssets("t:" + nameof(VariableMapAsset));

            for (int i = 0; i < guids.Length; i++)
            {
                IVariableMap map = AssetDatabase.LoadAssetAtPath<VariableMapAsset>(AssetDatabase.GUIDToAssetPath(guids[i]));

                if (map != null && map.TryGetVariable(CoreVariables.ROSTER, out VariableDefinition roster) && roster.TryGetField(field, out VariableRecordField found, out int _))
                {
                    return found.Count;
                }
            }

            return NO_ROSTER_FIELD;
        }

        /// <summary>
        /// The problem with the name of an entry of a list — none, or one an earlier entry has, at first — written with the
        /// noun the list's entries are called by: Kind, Effect. False where it has none, so nothing else of it is checked.
        /// </summary>
        internal static bool AddNameProblem(List<string> problems, string noun, string name, int index, int first)
            => AddNameProblem(problems, noun, noun + "s", name, index, first);

        /// <summary>As for any list, its entries' noun given in the plural too where it is not the noun and an s: Entries.</summary>
        internal static bool AddNameProblem(List<string> problems, string noun, string nouns, string name, int index, int first)
        {
            if (string.IsNullOrEmpty(name))
            {
                problems.Add($"{noun} {index} has no name");
                return false;
            }

            if (first != index)
            {
                problems.Add($"{nouns} {first} and {index} are both named {name}");
            }

            return true;
        }

        /// <summary>The problem with the name of the entry at index, as for any list; false where it has none.</summary>
        internal static bool AddNameProblem(List<string> problems, string noun, IReadOnlyList<IUsableEntry> entries, int index)
        {
            string name = entries[index].Name;

            return AddNameProblem(problems, noun, name, index, IndexOfEntry(entries, name));
        }

        /// <summary>Each kind with no name, or one an earlier kind has.</summary>
        internal static void AddKindNameProblems(List<string> problems, IReadOnlyList<KindEntry> kinds)
        {
            for (int i = 0; i < kinds.Count; i++)
            {
                string name = kinds[i].Name;

                AddNameProblem(problems, "Kind", name, i, IndexOfKind(kinds, name));
            }
        }

        /// <summary>Each effect with no name, or one an earlier effect has.</summary>
        internal static void AddEffectNameProblems(List<string> problems, IReadOnlyList<EffectEntry> effects)
        {
            for (int i = 0; i < effects.Count; i++)
            {
                string name = effects[i].Name;

                AddNameProblem(problems, "Effect", name, i, IndexOfEffect(effects, name));
            }
        }

        /// <summary>
        /// The problems of an entry's name, of its description and of what using it says. The description and what using it
        /// says can show each number the entry's effect is given, and what a use on one member says, that member's name.
        /// </summary>
        internal static void AddKeyProblems(List<string> problems, IUsableEntry entry, IReadOnlyList<EffectEntry> effects, ISheetTexts texts)
        {
            EffectEntry effect    = FindEffect(effects, entry.Effect);
            bool        hasFirst  = effect != null && TakesNumber(effect.First);
            bool        hasSecond = effect != null && TakesNumber(effect.Second);
            bool        hasName   = entry.Target == ItemTarget.One;

            AddKeyProblem(problems, entry.Name, "name key", entry.NameKey, texts);
            AddDescriptionProblems(problems, entry.Name, entry.DescriptionKey, hasFirst, hasSecond, texts);
            AddNoticeProblems(problems, entry.Name, "used text", entry.UsedText, hasName, hasFirst, hasSecond, texts);
            AddNoticeProblems(problems, entry.Name, "no effect text", entry.NoEffectText, hasName, hasFirst, hasSecond, texts);

            // Refused before anyone is chosen.
            AddNoticeProblems(problems, entry.Name, "refused text", entry.RefusedText, false, hasFirst, hasSecond, texts);
        }

        /// <summary>
        /// A key not written <c>Sheet/Key</c>, or one no sheet holds, named as its owner's, by what it is for: name key,
        /// title key. A player's text is then read with no check of its own, and shown as written, so a command in it is a
        /// problem too.
        /// </summary>
        internal static void AddKeyProblem(List<string> problems, string owner, string label, string key, ISheetTexts texts)
        {
            if (HasText(problems, owner, label, key, texts))
            {
                AddTextProblems(problems, owner, label, key, texts.PlainProblems(key));
            }
        }

        /// <summary>As for any key, for a text the menu reads as marked up: a page's.</summary>
        internal static void AddMarkupKeyProblem(List<string> problems, string owner, string label, string key, ISheetTexts texts)
        {
            if (HasText(problems, owner, label, key, texts))
            {
                AddTextProblems(problems, owner, label, key, texts.Problems(key));
            }
        }

        /// <summary>
        /// As for a marked-up text, a description also showing the first number its owner's effect is given where it
        /// <paramref name="hasFirst" />, and the second where it <paramref name="hasSecond" />.
        /// </summary>
        internal static void AddDescriptionProblems(List<string> problems, string owner, string key, bool hasFirst, bool hasSecond, ISheetTexts texts)
        {
            if (HasText(problems, owner, DESCRIPTION, key, texts))
            {
                AddTextProblems(problems, owner, DESCRIPTION, key, texts.DescriptionProblems(key, hasFirst, hasSecond));
            }
        }

        /// <summary>
        /// The problems with an entry's use of an effect: none where the menu can use it, one the database does not
        /// declare, a name argument left empty, a status argument naming none of <paramref name="statuses" />, or a choice
        /// starting on a member for an entry not used on one. Returns the effect, for a database's own checks of it; null
        /// where the entry names none, or one not declared.
        /// </summary>
        internal static EffectEntry AddEffectProblems(List<string> problems, IUsableEntry entry, IReadOnlyList<EffectEntry> effects, IStatusNames statuses)
        {
            string      name   = entry.Name;
            EffectEntry effect = FindEffect(effects, entry.Effect);

            if (string.IsNullOrEmpty(entry.Effect))
            {
                if (entry.UsableInMenu)
                {
                    problems.Add($"{name} can be used in the menu but has no effect");
                }
            }
            else if (effect == null)
            {
                problems.Add($"{name}'s effect '{entry.Effect}' is not one the database declares");
            }
            else
            {
                AddArgumentProblem(problems, name, entry.FirstArgument, effect.First, "first argument", statuses);
                AddArgumentProblem(problems, name, entry.SecondArgument, effect.Second, "second argument", statuses);
            }

            if (entry.FindsTarget && entry.Target != ItemTarget.One)
            {
                problems.Add($"{name} starts on a member it would change, but is not used on one member");
            }

            return effect;
        }

        /// <summary>
        /// The problems with the variables that must hold for something to be shown, checked against
        /// <paramref name="bools" />, the map's single Bools: a row left at None, or a name that is none of them.
        /// </summary>
        internal static void AddShownWhenProblems(List<string> problems, string owner, IReadOnlyList<string> shownWhen, IReadOnlyList<string> bools)
        {
            for (int i = 0; i < shownWhen.Count; i++)
            {
                if (string.IsNullOrEmpty(shownWhen[i]))
                {
                    problems.Add($"{owner} is shown when nothing holds, a row of its Shown When left at None");
                }
                else if (!Holds(bools, shownWhen[i]))
                {
                    problems.Add($"{owner} is shown when {shownWhen[i]} holds, which is not a single Bool of the variable map outside Temp");
                }
            }
        }

        /// <summary>
        /// The sheets the entries' keys are in, each key's part before <c>/</c>, and those of the words their marked-up texts
        /// show, sorted.
        /// </summary>
        internal static void WriteSheets(BinaryWriter writer, IReadOnlyList<IUsableEntry> entries, ISheetTexts texts)
        {
            List<string> sheets = new List<string>();

            for (int i = 0; i < entries.Count; i++)
            {
                AddSheet(sheets, entries[i].NameKey);
                AddMarkupSheets(sheets, entries[i].DescriptionKey, texts);
                AddMarkupSheets(sheets, entries[i].UsedText, texts);
                AddMarkupSheets(sheets, entries[i].NoEffectText, texts);
                AddMarkupSheets(sheets, entries[i].RefusedText, texts);
            }

            WriteSheets(writer, sheets);
        }

        /// <summary>The sheets gathered by <see cref="AddSheet" />, sorted by name, each as its name's hash.</summary>
        internal static void WriteSheets(BinaryWriter writer, List<string> sheets)
        {
            sheets.Sort(StringComparer.Ordinal);

            writer.Write((ushort)sheets.Count);

            for (int i = 0; i < sheets.Count; i++)
            {
                writer.Write(Fnv1a64.Hash(sheets[i]));
            }
        }

        /// <summary>Each kind's name hash, where its icon came from, and how it is made: its pixels per unit and filter mode.</summary>
        internal static void WriteKinds(BinaryWriter writer, IReadOnlyList<KindEntry> kinds, IIconEncoder icons)
        {
            ulong[]  names   = new ulong[kinds.Count];
            Sprite[] sprites = KindIcons(kinds);

            for (int i = 0; i < kinds.Count; i++)
            {
                names[i] = Fnv1a64.Hash(kinds[i].Name);
            }

            WriteIcons(writer, names, sprites, icons);
        }

        /// <summary>Each kind's icon's length, then the icons' PNGs one after another, a kind with none written empty.</summary>
        internal static void WriteKindIcons(BinaryWriter writer, IReadOnlyList<KindEntry> kinds, IIconEncoder icons)
        {
            WriteIconImages(writer, KindIcons(kinds), icons);
        }

        /// <summary>
        /// The hash of each name an icon belongs to, where the icon came from, and how it is made: its pixels per unit and
        /// filter mode. A name with no icon is written all the same.
        /// </summary>
        internal static void WriteIcons(BinaryWriter writer, ulong[] names, Sprite[] sprites, IIconEncoder icons)
        {
            writer.Write((ushort)names.Length);

            for (int i = 0; i < names.Length; i++)
            {
                Sprite icon = sprites[i];

                writer.Write(names[i]);
                writer.Write(icon == null ? 0UL : icons.SourceOf(icon));
                writer.Write(icon == null ? 0f : icon.pixelsPerUnit);
                writer.Write(icon == null ? (byte)FilterMode.Point : (byte)icon.texture.filterMode);
            }
        }

        /// <summary>Each icon's length, then the icons' PNGs one after another, one with none written empty.</summary>
        internal static void WriteIconImages(BinaryWriter writer, Sprite[] sprites, IIconEncoder icons)
        {
            byte[][] images = new byte[sprites.Length][];

            for (int i = 0; i < sprites.Length; i++)
            {
                Sprite icon = sprites[i];

                images[i] = icon == null ? Array.Empty<byte>() : icons.EncodeToPng(icon);
            }

            for (int i = 0; i < images.Length; i++)
            {
                writer.Write(images[i].Length);
            }

            for (int i = 0; i < images.Length; i++)
            {
                writer.Write(images[i]);
            }
        }

        /// <summary>Each effect's name hash and its sound's.</summary>
        internal static void WriteEffects(BinaryWriter writer, IReadOnlyList<EffectEntry> effects)
        {
            writer.Write((ushort)effects.Count);

            for (int i = 0; i < effects.Count; i++)
            {
                writer.Write(HashOrNone(effects[i].Name));
                writer.Write(effects[i].Sound);
            }
        }

        /// <summary>The hashes of an entry's name and of its keys, 0 for a key it has none of.</summary>
        internal static void WriteNames(BinaryWriter writer, IUsableEntry entry)
        {
            writer.Write(Fnv1a64.Hash(entry.Name));
            writer.Write(HashOrNone(entry.NameKey));
            writer.Write(HashOrNone(entry.DescriptionKey));
        }

        /// <summary>Whether an entry has anything for its menu to say, in a notice.</summary>
        internal static bool HasNotices(IUsableEntry entry)
        {
            return !string.IsNullOrEmpty(entry.UsedText) || !string.IsNullOrEmpty(entry.NoEffectText) || !string.IsNullOrEmpty(entry.RefusedText);
        }

        /// <summary>The hashes of the keys of what the menu says of an entry once used and where it would change nothing, 0 for none.</summary>
        internal static void WriteUseTexts(BinaryWriter writer, IUsableEntry entry)
        {
            writer.Write(HashOrNone(entry.UsedText));
            writer.Write(HashOrNone(entry.NoEffectText));
        }

        /// <summary>
        /// An entry's effect's hash, 0 for none; its flags; and its two arguments, each as its effect declares it, and 0
        /// where the effect reads nothing, whatever the entry still holds there.
        /// </summary>
        internal static void WriteUse(BinaryWriter writer, IUsableEntry entry, IReadOnlyList<EffectEntry> effects)
        {
            EffectEntry effect = FindEffect(effects, entry.Effect);

            writer.Write(HashOrNone(entry.Effect));
            writer.Write(Flags(entry));
            writer.Write(Argument(entry.FirstArgument, effect == null ? null : effect.First));
            writer.Write(Argument(entry.SecondArgument, effect == null ? null : effect.Second));
        }

        /// <summary>What a shop asks for one of an entry, then what it gives for one.</summary>
        internal static void WritePrices(BinaryWriter writer, IGoodsEntry entry)
        {
            writer.Write(entry.Price);
            writer.Write(entry.SellPrice);
        }

        /// <summary>The names of the variables that must hold for something to be shown.</summary>
        internal static void WriteShownWhen(BinaryWriter writer, IReadOnlyList<string> shownWhen)
        {
            writer.Write((ushort)shownWhen.Count);

            for (int i = 0; i < shownWhen.Count; i++)
            {
                writer.Write(shownWhen[i] ?? string.Empty);
            }
        }

        /// <summary>A file's beginning: its format's version, and its description's length and the description.</summary>
        internal static void WriteHeader(BinaryWriter writer, ushort version, byte[] description)
        {
            writer.Write(version);
            writer.Write(description.Length);
            writer.Write(description);
        }

        /// <summary>Whether a file begins with this version and this description, so was written from what they describe.</summary>
        internal static bool IsCurrent(byte[] file, ushort version, byte[] description)
        {
            if (file.Length < HEADER_SIZE + description.Length)
            {
                return false;
            }

            ReadOnlySpan<byte> written = file;

            if (BinaryPrimitives.ReadUInt16LittleEndian(written) != version)
            {
                return false;
            }

            if (BinaryPrimitives.ReadInt32LittleEndian(written.Slice(sizeof(ushort))) != description.Length)
            {
                return false;
            }

            return written.Slice(HEADER_SIZE, description.Length).SequenceEqual(description);
        }

        /// <summary>Writes the project's file, only when what it holds would change; true when it was written.</summary>
        internal static bool WriteIfChanged(string path, byte[] file)
        {
            if (File.Exists(path))
            {
                byte[] written = File.ReadAllBytes(path);

                if (written.AsSpan().SequenceEqual(file))
                {
                    return false;
                }
            }

            if (!AssetDatabase.IsValidFolder(STREAMING_ASSETS))
            {
                AssetDatabase.CreateFolder("Assets", "StreamingAssets");
            }

            File.WriteAllBytes(path, file);
            AssetDatabase.ImportAsset(path);

            return true;
        }

        private static Sprite[] KindIcons(IReadOnlyList<KindEntry> kinds)
        {
            Sprite[] icons = new Sprite[kinds.Count];

            for (int i = 0; i < kinds.Count; i++)
            {
                icons[i] = kinds[i].Icon;
            }

            return icons;
        }

        internal static ulong HashOrNone(string name)
        {
            return string.IsNullOrEmpty(name) ? 0UL : Fnv1a64.Hash(name);
        }

        /// <summary>The hash of the name of the sheet a key is in; 0 for a key left blank, or not written <c>Sheet/Key</c>.</summary>
        internal static ulong SheetHashOrNone(string key)
        {
            return IsKey(key) ? Fnv1a64.Hash(SheetOf(key)) : 0UL;
        }

        /// <summary>The sheet a key is in, its part before <c>/</c>, once; nothing for a key not written <c>Sheet/Key</c>.</summary>
        internal static void AddSheet(List<string> sheets, string key)
        {
            if (!IsKey(key))
            {
                return;
            }

            string sheet = SheetOf(key);

            if (!sheets.Contains(sheet))
            {
                sheets.Add(sheet);
            }
        }

        /// <summary>The sheet of a marked-up text's key, and those of the words it shows through its commands.</summary>
        internal static void AddMarkupSheets(List<string> sheets, string key, ISheetTexts texts)
        {
            if (!IsKey(key))
            {
                return;
            }

            string[] shown = texts.KeysShown(key);

            AddSheet(sheets, key);

            for (int i = 0; i < shown.Length; i++)
            {
                AddSheet(sheets, shown[i]);
            }
        }

        // Whether there is a text to check: a key left blank has none, and nothing wrong.
        private static bool HasText(List<string> problems, string owner, string label, string key, ISheetTexts texts)
        {
            if (string.IsNullOrEmpty(key))
            {
                return false;
            }

            if (!IsKey(key))
            {
                problems.Add($"{owner}'s {label} '{key}' is not written Sheet/Key");
                return false;
            }

            if (!texts.Holds(key))
            {
                problems.Add($"{owner}'s {label} '{key}' is in no sheet: add it to the spreadsheet, then pull and generate the text");
                return false;
            }

            return true;
        }

        private static void AddNoticeProblems(List<string> problems, string owner, string label, string key, bool hasName, bool hasFirst, bool hasSecond, ISheetTexts texts)
        {
            if (HasText(problems, owner, label, key, texts))
            {
                AddTextProblems(problems, owner, label, key, texts.NoticeProblems(key, hasName, hasFirst, hasSecond));
            }
        }

        private static void AddTextProblems(List<string> problems, string owner, string label, string key, string[] found)
        {
            for (int i = 0; i < found.Length; i++)
            {
                problems.Add($"{owner}'s {label} '{key}', in {found[i]}");
            }
        }

        private static bool TakesNumber(EffectArgumentDeclaration declaration)
        {
            return declaration.Kind == EffectArgumentKind.Number;
        }

        private static void AddArgumentProblem(List<string> problems, string entry, EffectArgument argument, EffectArgumentDeclaration declaration, string place, IStatusNames statuses)
        {
            string label = string.IsNullOrEmpty(declaration.Label) ? place : declaration.Label;
            bool   named = !string.IsNullOrEmpty(argument.Name);

            if (declaration.Kind == EffectArgumentKind.Name && !named)
            {
                problems.Add($"{entry}'s {label} names nothing");
            }
            else if (declaration.Kind == EffectArgumentKind.Status && named && !Contains(statuses.Names, argument.Name))
            {
                problems.Add($"{entry}'s {label} is '{argument.Name}', which is no status of the {StatusExport.TITLE}'s");
            }
        }

        private static bool Contains(IReadOnlyList<string> names, string name)
        {
            for (int i = 0; i < names.Count; i++)
            {
                if (names[i] == name)
                {
                    return true;
                }
            }

            return false;
        }

        private static byte Flags(IUsableEntry entry)
        {
            int usable = (entry.UsableInMenu ? DatabaseFile.USABLE_IN_MENU : 0) | (entry.UsableInBattle ? DatabaseFile.USABLE_IN_BATTLE : 0);
            int target = (entry.FindsTarget ? DatabaseFile.FINDS_TARGET : 0) | ((int)entry.Target << DatabaseFile.TARGET_SHIFT);

            return (byte)(usable | target);
        }

        private static long Argument(EffectArgument argument, EffectArgumentDeclaration declaration)
        {
            if (declaration == null)
            {
                return 0L;
            }

            switch (declaration.Kind)
            {
                case EffectArgumentKind.Number:
                    return argument.Number;
                case EffectArgumentKind.Name:
                case EffectArgumentKind.Status:
                    return unchecked((long)HashOrNone(argument.Name));
                case EffectArgumentKind.Toggle:
                    return argument.Number != 0 ? 1L : 0L;
                default:
                    return 0L;
            }
        }

        private static EffectEntry FindEffect(IReadOnlyList<EffectEntry> effects, string name)
        {
            int index = string.IsNullOrEmpty(name) ? -1 : IndexOfEffect(effects, name);

            return index < 0 ? null : effects[index];
        }

        private static int IndexOfEffect(IReadOnlyList<EffectEntry> effects, string name)
        {
            for (int i = 0; i < effects.Count; i++)
            {
                if (effects[i].Name == name)
                {
                    return i;
                }
            }

            return -1;
        }

        internal static bool Holds(IReadOnlyList<string> names, string name)
        {
            for (int i = 0; i < names.Count; i++)
            {
                if (names[i] == name)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Where the kind of this name comes in the list; -1 for none.</summary>
        internal static int IndexOfKind(IReadOnlyList<KindEntry> kinds, string name)
        {
            for (int i = 0; i < kinds.Count; i++)
            {
                if (kinds[i].Name == name)
                {
                    return i;
                }
            }

            return -1;
        }

        private static int IndexOfEntry(IReadOnlyList<IUsableEntry> entries, string name)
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

        private static string SheetOf(string key) => key.Substring(0, key.IndexOf(KEY_SEPARATOR));

        private static bool IsKey(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return false;
            }

            int separator = key.IndexOf(KEY_SEPARATOR);

            return separator > 0 && separator < key.Length - 1;
        }
    }
}
