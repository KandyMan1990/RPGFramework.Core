using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Hashing;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Writes the project's item database to the file a player reads (<see cref="ItemFile" />), and tells whether the
    /// file on disk holds the database as it is now, which the build check refuses it for not doing.
    /// </summary>
    internal static class ItemExport
    {
        internal const string FILE_PATH = "Assets/StreamingAssets/" + ItemFile.FILE_NAME;

        private const char KEY_SEPARATOR = '/';
        private const int  HEADER_SIZE   = sizeof(ushort) + sizeof(int);

        /// <summary>The paths of the project's item databases, of which there should be one.</summary>
        internal static string[] ProjectDatabasePaths()
        {
            string[] guids = AssetDatabase.FindAssets("t:" + nameof(ItemDatabaseAsset));
            string[] paths = new string[guids.Length];

            for (int i = 0; i < guids.Length; i++)
            {
                paths[i] = AssetDatabase.GUIDToAssetPath(guids[i]);
            }

            return paths;
        }

        /// <summary>What stops the database being exported; empty when nothing does.</summary>
        internal static string[] Problems(ItemDatabaseAsset database)
        {
            List<string> problems = new List<string>();

            IReadOnlyList<ItemKindEntry>   kinds   = database.Kinds;
            IReadOnlyList<ItemEffectEntry> effects = database.Effects;
            IReadOnlyList<ItemEntry>       items   = database.Items;

            for (int i = 0; i < kinds.Count; i++)
            {
                string name  = kinds[i].Name;
                int    first = IndexOfKind(kinds, name);

                if (string.IsNullOrEmpty(name))
                {
                    problems.Add($"Kind {i} has no name");
                }
                else if (first != i)
                {
                    problems.Add($"Kinds {first} and {i} are both named {name}");
                }
            }

            for (int i = 0; i < effects.Count; i++)
            {
                string name  = effects[i].Name;
                int    first = IndexOfEffect(effects, name);

                if (string.IsNullOrEmpty(name))
                {
                    problems.Add($"Effect {i} has no name");
                }
                else if (first != i)
                {
                    problems.Add($"Effects {first} and {i} are both named {name}");
                }

                CoreItemEffectDeclaration core = CoreItemEffectDeclarations.Find(name);

                if (core != null && !CoreItemEffectDeclarations.Matches(effects[i], core))
                {
                    string reads = CoreItemEffectDeclarations.Describe(core);

                    problems.Add($"{name} is Core's effect, which reads {reads}: Add Core's Effects declares it so");
                }
            }

            for (int i = 0; i < items.Count; i++)
            {
                ItemEntry item = items[i];
                string    name = item.Name;

                if (string.IsNullOrEmpty(name))
                {
                    problems.Add($"Item {i} has no name");
                    continue;
                }

                int first = IndexOfItem(items, name);

                if (first != i)
                {
                    problems.Add($"Items {first} and {i} are both named {name}");
                }

                if (string.IsNullOrEmpty(item.Kind))
                {
                    problems.Add($"{name} has no kind");
                }
                else if (IndexOfKind(kinds, item.Kind) < 0)
                {
                    problems.Add($"{name} is of kind '{item.Kind}', which the database does not declare");
                }

                if (!IsKeyOrEmpty(item.NameKey))
                {
                    problems.Add($"{name}'s name key '{item.NameKey}' is not written Sheet/Key");
                }

                if (!IsKeyOrEmpty(item.DescriptionKey))
                {
                    problems.Add($"{name}'s description key '{item.DescriptionKey}' is not written Sheet/Key");
                }

                AddEffectProblems(problems, item, effects);
            }

            return problems.ToArray();
        }

        /// <summary>
        /// Everything the file holds but the icons' pixels: the sheets, the kinds with where each icon came from, the
        /// effects with their sounds, and the items. Two files with the same description were written from the same
        /// database and icons.
        /// </summary>
        internal static byte[] Describe(ItemDatabaseAsset database, IItemIconEncoder icons)
        {
            IReadOnlyList<ItemKindEntry>   kinds   = database.Kinds;
            IReadOnlyList<ItemEffectEntry> effects = database.Effects;
            IReadOnlyList<ItemEntry>       items   = database.Items;
            string[]                       sheets  = SheetNames(items);

            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);

            writer.Write((ushort)sheets.Length);

            for (int i = 0; i < sheets.Length; i++)
            {
                writer.Write(sheets[i]);
            }

            writer.Write((ushort)kinds.Count);

            for (int i = 0; i < kinds.Count; i++)
            {
                Sprite icon = kinds[i].Icon;

                writer.Write(Fnv1a64.Hash(kinds[i].Name));
                writer.Write(icon == null ? 0UL : icons.SourceOf(icon));
                writer.Write(icon == null ? 0f : icon.pixelsPerUnit);
                writer.Write(icon == null ? (byte)FilterMode.Point : (byte)icon.texture.filterMode);
            }

            writer.Write((ushort)effects.Count);

            for (int i = 0; i < effects.Count; i++)
            {
                writer.Write(HashOrNone(effects[i].Name));
                writer.Write(effects[i].Sound);
            }

            writer.Write(items.Count);

            for (int i = 0; i < items.Count; i++)
            {
                ItemEntry       item   = items[i];
                ItemEffectEntry effect = FindEffect(effects, item.Effect);

                writer.Write(Fnv1a64.Hash(item.Name));
                writer.Write(HashOrNone(item.NameKey));
                writer.Write(HashOrNone(item.DescriptionKey));
                writer.Write(Fnv1a64.Hash(item.Kind));
                writer.Write(HashOrNone(item.Effect));
                writer.Write(Flags(item));
                writer.Write(Argument(item.FirstArgument, effect == null ? null : effect.First));
                writer.Write(Argument(item.SecondArgument, effect == null ? null : effect.Second));
            }

            writer.Flush();

            return stream.ToArray();
        }

        /// <summary>The file a player reads: the description, then each kind's icon.</summary>
        internal static byte[] Write(ItemDatabaseAsset database, IItemIconEncoder icons)
        {
            IReadOnlyList<ItemKindEntry> kinds       = database.Kinds;
            byte[]                       description = Describe(database, icons);
            byte[][]                     images      = new byte[kinds.Count][];

            for (int i = 0; i < kinds.Count; i++)
            {
                Sprite icon = kinds[i].Icon;

                images[i] = icon == null ? Array.Empty<byte>() : icons.EncodeToPng(icon);
            }

            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);

            writer.Write(ItemFile.VERSION);
            writer.Write(description.Length);
            writer.Write(description);

            for (int i = 0; i < images.Length; i++)
            {
                writer.Write(images[i].Length);
            }

            for (int i = 0; i < images.Length; i++)
            {
                writer.Write(images[i]);
            }

            writer.Flush();

            return stream.ToArray();
        }

        /// <summary>Whether a file was written from the database and its icons as they are now, by this version.</summary>
        internal static bool IsCurrent(byte[] file, ItemDatabaseAsset database, IItemIconEncoder icons)
        {
            byte[] description = Describe(database, icons);

            if (file.Length < HEADER_SIZE + description.Length)
            {
                return false;
            }

            ReadOnlySpan<byte> written = file;

            if (BinaryPrimitives.ReadUInt16LittleEndian(written) != ItemFile.VERSION)
            {
                return false;
            }

            if (BinaryPrimitives.ReadInt32LittleEndian(written.Slice(sizeof(ushort))) != description.Length)
            {
                return false;
            }

            return written.Slice(HEADER_SIZE, description.Length).SequenceEqual(description);
        }

        /// <summary>Whether the project's file holds the database as it is now.</summary>
        internal static bool IsExported(ItemDatabaseAsset database)
        {
            if (!File.Exists(FILE_PATH))
            {
                return false;
            }

            byte[] file = File.ReadAllBytes(FILE_PATH);

            return IsCurrent(file, database, new ItemIconEncoder());
        }

        /// <summary>Writes the project's file, only when what it holds would change; true when it was written.</summary>
        internal static bool Export(ItemDatabaseAsset database)
        {
            byte[] file = Write(database, new ItemIconEncoder());

            if (File.Exists(FILE_PATH))
            {
                byte[] written = File.ReadAllBytes(FILE_PATH);

                if (written.AsSpan().SequenceEqual(file))
                {
                    return false;
                }
            }

            if (!AssetDatabase.IsValidFolder("Assets/StreamingAssets"))
            {
                AssetDatabase.CreateFolder("Assets", "StreamingAssets");
            }

            File.WriteAllBytes(FILE_PATH, file);
            AssetDatabase.ImportAsset(FILE_PATH);

            return true;
        }

        private static string[] SheetNames(IReadOnlyList<ItemEntry> items)
        {
            List<string> sheets = new List<string>();

            for (int i = 0; i < items.Count; i++)
            {
                AddSheet(sheets, items[i].NameKey);
                AddSheet(sheets, items[i].DescriptionKey);
            }

            sheets.Sort(StringComparer.Ordinal);

            return sheets.ToArray();
        }

        private static void AddSheet(List<string> sheets, string key)
        {
            if (!IsKey(key))
            {
                return;
            }

            string sheet = key.Substring(0, key.IndexOf(KEY_SEPARATOR));

            if (!sheets.Contains(sheet))
            {
                sheets.Add(sheet);
            }
        }

        private static void AddEffectProblems(List<string> problems, ItemEntry item, IReadOnlyList<ItemEffectEntry> effects)
        {
            string name = item.Name;

            if (string.IsNullOrEmpty(item.Effect))
            {
                if (item.UsableInMenu)
                {
                    problems.Add($"{name} can be used in the menu but has no effect");
                }
            }
            else
            {
                ItemEffectEntry effect = FindEffect(effects, item.Effect);

                if (effect == null)
                {
                    problems.Add($"{name}'s effect '{item.Effect}' is not one the database declares");
                }
                else
                {
                    AddArgumentProblem(problems, name, item.FirstArgument, effect.First, "first argument");
                    AddArgumentProblem(problems, name, item.SecondArgument, effect.Second, "second argument");
                    AddCoreEffectProblem(problems, item);
                }
            }

            if (item.FindsTarget && item.Target != ItemTarget.One)
            {
                problems.Add($"{name} starts on a member it would change, but is not used on one member");
            }
        }

        private static void AddArgumentProblem(List<string> problems, string item, ItemArgument argument, ItemArgumentDeclaration declaration, string place)
        {
            if (declaration.Kind != ItemArgumentKind.Name || !string.IsNullOrEmpty(argument.Name))
            {
                return;
            }

            string label = string.IsNullOrEmpty(declaration.Label) ? place : declaration.Label;

            problems.Add($"{item}'s {label} names nothing");
        }

        // Core's effects read their numbers as they are, so a number that would heal backwards, or share out of nothing,
        // is refused here rather than checked as the item is used.
        private static void AddCoreEffectProblem(List<string> problems, ItemEntry item)
        {
            long first  = item.FirstArgument.Number;
            long second = item.SecondArgument.Number;

            switch (item.Effect)
            {
                case CoreItemEffects.HEAL:
                    if (first < 0 || second < 0)
                    {
                        problems.Add($"{item.Name}'s {CoreItemEffectDeclarations.AMOUNT} and {CoreItemEffectDeclarations.PERCENT} cannot be below 0");
                    }
                    else if (first == 0 && second == 0)
                    {
                        problems.Add($"{item.Name} heals nothing: give it an {CoreItemEffectDeclarations.AMOUNT}, a {CoreItemEffectDeclarations.PERCENT} or both");
                    }

                    break;
                case CoreItemEffects.REVIVE:
                    if (second <= 0)
                    {
                        problems.Add($"{item.Name}'s {CoreItemEffectDeclarations.OF} must be above 0: 8 for a {CoreItemEffectDeclarations.SHARE} of 1 to revive with an eighth");
                    }
                    else if (first < 0)
                    {
                        problems.Add($"{item.Name}'s {CoreItemEffectDeclarations.SHARE} cannot be below 0");
                    }

                    break;
            }
        }

        private static ulong HashOrNone(string name)
        {
            return string.IsNullOrEmpty(name) ? 0UL : Fnv1a64.Hash(name);
        }

        private static byte Flags(ItemEntry item)
        {
            int usable = (item.UsableInMenu ? ItemFile.USABLE_IN_MENU : 0) | (item.UsableInBattle ? ItemFile.USABLE_IN_BATTLE : 0);
            int target = (item.FindsTarget ? ItemFile.FINDS_TARGET : 0) | ((int)item.Target << ItemFile.TARGET_SHIFT);

            return (byte)(usable | target);
        }

        // What the effect declares the argument to hold, written as the file holds it; nothing for an argument it reads
        // nothing from, whatever the item still holds there.
        private static long Argument(ItemArgument argument, ItemArgumentDeclaration declaration)
        {
            if (declaration == null)
            {
                return 0L;
            }

            switch (declaration.Kind)
            {
                case ItemArgumentKind.Number:
                    return argument.Number;
                case ItemArgumentKind.Name:
                    return unchecked((long)HashOrNone(argument.Name));
                case ItemArgumentKind.Toggle:
                    return argument.Number != 0 ? 1L : 0L;
                default:
                    return 0L;
            }
        }

        private static ItemEffectEntry FindEffect(IReadOnlyList<ItemEffectEntry> effects, string name)
        {
            int index = string.IsNullOrEmpty(name) ? -1 : IndexOfEffect(effects, name);

            return index < 0 ? null : effects[index];
        }

        private static int IndexOfEffect(IReadOnlyList<ItemEffectEntry> effects, string name)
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

        private static bool IsKeyOrEmpty(string key)
        {
            return string.IsNullOrEmpty(key) || IsKey(key);
        }

        private static bool IsKey(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return false;
            }

            int separator = key.IndexOf(KEY_SEPARATOR);

            return separator > 0 && separator < key.Length - 1;
        }

        private static int IndexOfKind(IReadOnlyList<ItemKindEntry> kinds, string name)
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

        private static int IndexOfItem(IReadOnlyList<ItemEntry> items, string name)
        {
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].Name == name)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
