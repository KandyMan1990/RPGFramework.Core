using System.Collections.Generic;
using System.IO;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor.Dialogue;
using RPGFramework.Hashing;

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

        /// <summary>What stops the project's database being exported; empty when nothing does.</summary>
        internal static string[] ProjectProblems(ItemDatabaseAsset database)
        {
            return Problems(database, new StatusNames(), new MenuTextValidator());
        }

        /// <summary>What stops the database being exported, its cures checked against these statuses and its keys against these sheets; empty when nothing does.</summary>
        internal static string[] Problems(ItemDatabaseAsset database, IStatusNames statuses, ISheetTexts texts)
        {
            List<string> problems = new List<string>();

            IReadOnlyList<KindEntry>   kinds   = database.Kinds;
            IReadOnlyList<EffectEntry> effects = database.Effects;
            IReadOnlyList<ItemEntry>   items   = database.Items;

            DatabaseExport.AddKindNameProblems(problems, kinds);
            DatabaseExport.AddEffectNameProblems(problems, effects);
            CoreEffectDeclarations.AddDeclarationProblems(problems, effects, CoreEffectDeclarations.Items);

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
                else if (DatabaseExport.IndexOfKind(kinds, item.Kind) < 0)
                {
                    problems.Add($"{item.Name} is of kind '{item.Kind}', which the database does not declare");
                }

                DatabaseExport.AddKeyProblems(problems, item, effects, texts);

                if (DatabaseExport.AddEffectProblems(problems, item, effects, statuses) != null)
                {
                    CoreEffectDeclarations.AddArgumentProblems(problems, item);
                }
            }

            return problems.ToArray();
        }

        /// <summary>
        /// Everything the file holds but the icons' pixels: the sheets, the kinds with where each icon came from, the
        /// effects with their sounds, and the items. Two files with the same description were written from the same
        /// database and icons.
        /// </summary>
        internal static byte[] Describe(ItemDatabaseAsset database, IIconEncoder icons, ISheetTexts texts)
        {
            IReadOnlyList<KindEntry>   kinds   = database.Kinds;
            IReadOnlyList<EffectEntry> effects = database.Effects;
            IReadOnlyList<ItemEntry>   items   = database.Items;

            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);

            DatabaseExport.WriteSheetNames(writer, items, texts);
            DatabaseExport.WriteKinds(writer, kinds, icons);
            DatabaseExport.WriteEffects(writer, effects);

            writer.Write(items.Count);

            for (int i = 0; i < items.Count; i++)
            {
                ItemEntry item = items[i];

                DatabaseExport.WriteNames(writer, item);
                DatabaseExport.WriteUseTexts(writer, item);
                writer.Write(DatabaseExport.HashOrNone(item.RefusedText));
                writer.Write(Fnv1a64.Hash(item.Kind));
                DatabaseExport.WritePrices(writer, item);
                DatabaseExport.WriteUse(writer, item, effects);
            }

            writer.Flush();

            return stream.ToArray();
        }

        /// <summary>The file a player reads: the description, then each kind's icon.</summary>
        internal static byte[] Write(ItemDatabaseAsset database, IIconEncoder icons, ISheetTexts texts)
        {
            byte[] description = Describe(database, icons, texts);

            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);

            DatabaseExport.WriteHeader(writer, ItemFile.VERSION, description);
            DatabaseExport.WriteKindIcons(writer, database.Kinds, icons);

            writer.Flush();

            return stream.ToArray();
        }

        /// <summary>Whether a file was written from the database and its icons as they are now, by this version.</summary>
        internal static bool IsCurrent(byte[] file, ItemDatabaseAsset database, IIconEncoder icons, ISheetTexts texts)
        {
            return DatabaseExport.IsCurrent(file, ItemFile.VERSION, Describe(database, icons, texts));
        }

        /// <summary>Whether the project's file holds the database as it is now.</summary>
        internal static bool IsExported(ItemDatabaseAsset database)
        {
            if (!File.Exists(FILE_PATH))
            {
                return false;
            }

            byte[] file = File.ReadAllBytes(FILE_PATH);

            return IsCurrent(file, database, new IconEncoder(), new MenuTextValidator());
        }

        /// <summary>Writes the project's file, only when what it holds would change; true when it was written.</summary>
        internal static bool Export(ItemDatabaseAsset database)
        {
            byte[] file = Write(database, new IconEncoder(), new MenuTextValidator());

            return DatabaseExport.WriteIfChanged(FILE_PATH, file);
        }
    }
}
