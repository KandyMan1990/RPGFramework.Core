using System;
using System.Collections.Generic;
using System.IO;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor.Dialogue;
using RPGFramework.Core.Memory;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Writes the project's status database to the file a player reads (<see cref="StatusFile" />), and tells whether the
    /// file on disk holds the database as it is now, which the build check refuses it for not doing.
    /// </summary>
    internal static class StatusExport
    {
        internal const string FILE_PATH = "Assets/StreamingAssets/" + StatusFile.FILE_NAME;
        internal const string TITLE     = "Status Database";

        /// <summary>The paths of the project's status databases, of which there should be one or none.</summary>
        internal static string[] ProjectDatabasePaths()
        {
            return DatabaseExport.ProjectDatabasePaths<StatusDatabaseAsset>();
        }

        /// <summary>What stops the database being exported in this project, checked against its variable map.</summary>
        internal static string[] ProjectProblems(StatusDatabaseAsset database)
        {
            return Problems(database, DatabaseExport.RosterFieldCount(CoreVariables.ROSTER_STATUSES), new MenuTextValidator());
        }

        /// <summary>
        /// What stops the database being exported, the statuses that outlast a battle checked against the
        /// <paramref name="rosterSlots" /> each member has for them; empty when nothing does.
        /// </summary>
        internal static string[] Problems(StatusDatabaseAsset database, int rosterSlots, ISheetTexts texts)
        {
            List<string>               problems = new List<string>();
            IReadOnlyList<StatusEntry> statuses = database.Statuses;
            int                        lasting  = 0;

            for (int i = 0; i < statuses.Count; i++)
            {
                StatusEntry status = statuses[i];

                if (!status.EndsWithTheBattle)
                {
                    lasting++;
                }

                if (!DatabaseExport.AddNameProblem(problems, "Status", "Statuses", status.Name, i, IndexOf(statuses, status.Name)))
                {
                    continue;
                }

                DatabaseExport.AddKeyProblem(problems, status.Name, "name key", status.NameKey, texts);
                AddWalkingProblems(problems, status);
            }

            if (rosterSlots != DatabaseExport.NO_ROSTER_FIELD && lasting > rosterSlots)
            {
                string slots = VariablePath.Field(CoreVariables.ROSTER, CoreVariables.ROSTER_STATUSES);

                problems.Add($"{lasting} statuses outlast a battle, but the variable map's '{slots}' holds {rosterSlots}: give it as many");
            }

            return problems.ToArray();
        }

        /// <summary>
        /// Everything the file holds but the icons' pixels: each status's name with where its icon came from, then the
        /// statuses. Two files with the same description were written from the same database and icons.
        /// </summary>
        internal static byte[] Describe(StatusDatabaseAsset database, IIconEncoder icons)
        {
            return Describe(database.Statuses, icons);
        }

        /// <summary>The file a player reads: the description, then each status's icon.</summary>
        internal static byte[] Write(StatusDatabaseAsset database, IIconEncoder icons)
        {
            return Write(database.Statuses, icons);
        }

        /// <summary>The file a project with no Status Database ships, holding none, so a missing file is never asked for.</summary>
        internal static byte[] WriteEmpty(IIconEncoder icons)
        {
            return Write(Array.Empty<StatusEntry>(), icons);
        }

        /// <summary>Whether a file was written from the database and its icons as they are now, by this version.</summary>
        internal static bool IsCurrent(byte[] file, StatusDatabaseAsset database, IIconEncoder icons)
        {
            return DatabaseExport.IsCurrent(file, StatusFile.VERSION, Describe(database, icons));
        }

        /// <summary>Whether the project's file holds the database as it is now.</summary>
        internal static bool IsExported(StatusDatabaseAsset database)
        {
            return File.Exists(FILE_PATH) && IsCurrent(File.ReadAllBytes(FILE_PATH), database, new IconEncoder());
        }

        /// <summary>Writes the project's file, only when what it holds would change; true when it was written.</summary>
        internal static bool Export(StatusDatabaseAsset database)
        {
            byte[] file = Write(database, new IconEncoder());

            return DatabaseExport.WriteIfChanged(FILE_PATH, file);
        }

        /// <summary>Whether the project's file holds no statuses, as a project with no Status Database ships.</summary>
        internal static bool IsEmptyExported()
        {
            if (!File.Exists(FILE_PATH))
            {
                return false;
            }

            byte[] empty = Describe(Array.Empty<StatusEntry>(), new IconEncoder());

            return DatabaseExport.IsCurrent(File.ReadAllBytes(FILE_PATH), StatusFile.VERSION, empty);
        }

        /// <summary>Writes a file of no statuses, only where it holds something else; true when it was written.</summary>
        internal static bool ExportEmpty()
        {
            return DatabaseExport.WriteIfChanged(FILE_PATH, WriteEmpty(new IconEncoder()));
        }

        private static byte[] Describe(IReadOnlyList<StatusEntry> statuses, IIconEncoder icons)
        {
            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);

            DatabaseExport.WriteIcons(writer, Names(statuses), Icons(statuses), icons);

            for (int i = 0; i < statuses.Count; i++)
            {
                StatusEntry      status  = statuses[i];
                WalkingLossEntry walking = status.Walking;

                writer.Write(Fnv1a64.Hash(status.Name));
                writer.Write(DatabaseExport.HashOrNone(status.NameKey));
                writer.Write(Flags(status));
                writer.Write(walking.Every);
                writer.Write(walking.Amount);
                writer.Write(walking.Percent);
                writer.Write(walking.Sound);
            }

            writer.Flush();

            return stream.ToArray();
        }

        private static byte[] Write(IReadOnlyList<StatusEntry> statuses, IIconEncoder icons)
        {
            byte[] description = Describe(statuses, icons);

            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);

            DatabaseExport.WriteHeader(writer, StatusFile.VERSION, description);
            DatabaseExport.WriteIconImages(writer, Icons(statuses), icons);

            writer.Flush();

            return stream.ToArray();
        }

        private static void AddWalkingProblems(List<string> problems, StatusEntry status)
        {
            WalkingLossEntry walking = status.Walking;

            if (walking.Every < 0f || walking.Amount < 0 || walking.Percent < 0)
            {
                problems.Add($"{status.Name}'s walking Every, Amount and Percent cannot be below 0");
                return;
            }

            if (walking.Every == 0f)
            {
                return;
            }

            if (walking.Amount == 0 && walking.Percent == 0)
            {
                problems.Add($"{status.Name} takes nothing every {walking.Every} seconds walked: give it an Amount, a Percent or both, or an Every of 0");
            }

            if (status.EndsWithTheBattle)
            {
                problems.Add($"{status.Name} ends with the battle, so no one walks with it: give its walking an Every of 0");
            }
        }

        private static byte Flags(StatusEntry status)
        {
            int refuses = status.RefusesHealing ? StatusFile.REFUSES_HEALING : 0;
            int stops   = status.StopsCasting ? StatusFile.STOPS_CASTING : 0;

            return (byte)(refuses | stops);
        }

        private static ulong[] Names(IReadOnlyList<StatusEntry> statuses)
        {
            ulong[] names = new ulong[statuses.Count];

            for (int i = 0; i < statuses.Count; i++)
            {
                names[i] = Fnv1a64.Hash(statuses[i].Name);
            }

            return names;
        }

        private static Sprite[] Icons(IReadOnlyList<StatusEntry> statuses)
        {
            Sprite[] icons = new Sprite[statuses.Count];

            for (int i = 0; i < statuses.Count; i++)
            {
                icons[i] = statuses[i].Icon;
            }

            return icons;
        }

        private static int IndexOf(IReadOnlyList<StatusEntry> statuses, string name)
        {
            for (int i = 0; i < statuses.Count; i++)
            {
                if (statuses[i].Name == name)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
