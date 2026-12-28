using System.Collections.Generic;
using System.IO;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor.Dialogue;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Writes the project's spell database to the file a player reads (<see cref="SpellFile" />), and tells whether the
    /// file on disk holds the database as it is now, which the build check refuses it for not doing.
    /// </summary>
    internal static class SpellExport
    {
        internal const string FILE_PATH = "Assets/StreamingAssets/" + SpellFile.FILE_NAME;
        internal const string TITLE     = "Spell Database";

        /// <summary>The paths of the project's spell databases, of which there should be one or none.</summary>
        internal static string[] ProjectDatabasePaths()
        {
            return DatabaseExport.ProjectDatabasePaths<SpellDatabaseAsset>();
        }

        /// <summary>What stops the project's database being exported; empty when nothing does.</summary>
        internal static string[] ProjectProblems(SpellDatabaseAsset database)
        {
            return Problems(database, new StatusNames(), new MenuTextValidator());
        }

        /// <summary>What stops the database being exported, its cures checked against these statuses and its keys against these sheets; empty when nothing does.</summary>
        internal static string[] Problems(SpellDatabaseAsset database, IStatusNames statuses, ISheetTexts texts)
        {
            List<string> problems = new List<string>();

            IReadOnlyList<EffectEntry> effects = database.Effects;
            IReadOnlyList<SpellEntry>  spells  = database.Spells;

            DatabaseExport.AddEffectNameProblems(problems, effects);
            CoreEffectDeclarations.AddDeclarationProblems(problems, effects, CoreEffectDeclarations.Spells);

            for (int i = 0; i < spells.Count; i++)
            {
                if (!DatabaseExport.AddNameProblem(problems, "Spell", spells, i))
                {
                    continue;
                }

                DatabaseExport.AddKeyProblems(problems, spells[i], effects, texts);

                if (DatabaseExport.AddEffectProblems(problems, spells[i], effects, statuses) != null)
                {
                    CoreEffectDeclarations.AddArgumentProblems(problems, spells[i]);
                }
            }

            return problems.ToArray();
        }

        /// <summary>
        /// Everything the file holds: the sheets, the effects with their sounds, and the spells. Two files with the same
        /// description were written from the same database.
        /// </summary>
        internal static byte[] Describe(SpellDatabaseAsset database, ISheetTexts texts)
        {
            IReadOnlyList<EffectEntry> effects = database.Effects;
            IReadOnlyList<SpellEntry>  spells  = database.Spells;

            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);

            DatabaseExport.WriteSheetNames(writer, spells, texts);
            DatabaseExport.WriteEffects(writer, effects);

            writer.Write(spells.Count);

            for (int i = 0; i < spells.Count; i++)
            {
                DatabaseExport.WriteNames(writer, spells[i]);
                DatabaseExport.WriteUseTexts(writer, spells[i]);
                DatabaseExport.WritePrices(writer, spells[i]);
                DatabaseExport.WriteUse(writer, spells[i], effects);
            }

            writer.Flush();

            return stream.ToArray();
        }

        /// <summary>The file a player reads: the version, then the description.</summary>
        internal static byte[] Write(SpellDatabaseAsset database, ISheetTexts texts)
        {
            byte[] description = Describe(database, texts);

            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);

            DatabaseExport.WriteHeader(writer, SpellFile.VERSION, description);

            writer.Flush();

            return stream.ToArray();
        }

        /// <summary>Whether a file was written from the database as it is now, by this version.</summary>
        internal static bool IsCurrent(byte[] file, SpellDatabaseAsset database, ISheetTexts texts)
        {
            return DatabaseExport.IsCurrent(file, SpellFile.VERSION, Describe(database, texts));
        }

        /// <summary>Whether the project's file holds the database as it is now.</summary>
        internal static bool IsExported(SpellDatabaseAsset database)
        {
            if (!File.Exists(FILE_PATH))
            {
                return false;
            }

            byte[] file = File.ReadAllBytes(FILE_PATH);

            return IsCurrent(file, database, new MenuTextValidator());
        }

        /// <summary>Writes the project's file, only when what it holds would change; true when it was written.</summary>
        internal static bool Export(SpellDatabaseAsset database)
        {
            return DatabaseExport.WriteIfChanged(FILE_PATH, Write(database, new MenuTextValidator()));
        }
    }
}
