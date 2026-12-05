using System;
using System.Collections.Generic;
using System.IO;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Hashing;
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
        internal const string TITLE     = "Item Database";

        /// <summary>The paths of the project's item databases, of which there should be one.</summary>
        internal static string[] ProjectDatabasePaths()
        {
            return DatabaseExport.ProjectDatabasePaths<ItemDatabaseAsset>();
        }

        /// <summary>What stops the database being exported; empty when nothing does.</summary>
        internal static string[] Problems(ItemDatabaseAsset database)
        {
            List<string> problems = new List<string>();

            IReadOnlyList<ItemKindEntry> kinds   = database.Kinds;
            IReadOnlyList<EffectEntry>   effects = database.Effects;
            IReadOnlyList<ItemEntry>     items   = database.Items;

            for (int i = 0; i < kinds.Count; i++)
            {
                string name = kinds[i].Name;

                DatabaseExport.AddNameProblem(problems, "Kind", name, i, IndexOfKind(kinds, name));
            }

            DatabaseExport.AddEffectNameProblems(problems, effects);

            for (int i = 0; i < effects.Count; i++)
            {
                string                    name = effects[i].Name;
                CoreItemEffectDeclaration core = CoreItemEffectDeclarations.Find(name);

                if (core != null && !CoreItemEffectDeclarations.Matches(effects[i], core))
                {
                    string reads = CoreItemEffectDeclarations.Describe(core);

                    problems.Add($"{name} is Core's effect, which reads {reads}: Add Core's Effects declares it so");
                }
            }

            for (int i = 0; i < items.Count; i++)
            {
                if (!DatabaseExport.AddNameProblem(problems, "Item", items, i))
                {
                    continue;
                }

                ItemEntry item = items[i];

                if (string.IsNullOrEmpty(item.Kind))
                {
                    problems.Add($"{item.Name} has no kind");
                }
                else if (IndexOfKind(kinds, item.Kind) < 0)
                {
                    problems.Add($"{item.Name} is of kind '{item.Kind}', which the database does not declare");
                }

                DatabaseExport.AddKeyProblems(problems, item);

                if (DatabaseExport.AddEffectProblems(problems, item, effects) != null)
                {
                    AddCoreEffectProblem(problems, item);
                }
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
            IReadOnlyList<ItemKindEntry> kinds   = database.Kinds;
            IReadOnlyList<EffectEntry>   effects = database.Effects;
            IReadOnlyList<ItemEntry>     items   = database.Items;

            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);

            DatabaseExport.WriteSheetNames(writer, items);

            writer.Write((ushort)kinds.Count);

            for (int i = 0; i < kinds.Count; i++)
            {
                Sprite icon = kinds[i].Icon;

                writer.Write(Fnv1a64.Hash(kinds[i].Name));
                writer.Write(icon == null ? 0UL : icons.SourceOf(icon));
                writer.Write(icon == null ? 0f : icon.pixelsPerUnit);
                writer.Write(icon == null ? (byte)FilterMode.Point : (byte)icon.texture.filterMode);
            }

            DatabaseExport.WriteEffects(writer, effects);

            writer.Write(items.Count);

            for (int i = 0; i < items.Count; i++)
            {
                ItemEntry item = items[i];

                DatabaseExport.WriteNames(writer, item);
                writer.Write(Fnv1a64.Hash(item.Kind));
                DatabaseExport.WriteUse(writer, item, effects);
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

            DatabaseExport.WriteHeader(writer, ItemFile.VERSION, description);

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
            return DatabaseExport.IsCurrent(file, ItemFile.VERSION, Describe(database, icons));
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

            return DatabaseExport.WriteIfChanged(FILE_PATH, file);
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
    }
}
