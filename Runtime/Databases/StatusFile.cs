using System.IO;
using UnityEngine;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// How the Status Database's export writes the game's statuses to StreamingAssets, and how a player reads them back.
    /// Little endian throughout: a version, then the description's length and the description — each status's name with where
    /// its icon came from, then the statuses — from which the build check tells a stale file; then each icon's length, and
    /// the icons' PNGs one after another.
    /// </summary>
    internal static class StatusFile
    {
#if UNITY_EDITOR
        internal const ushort VERSION = 1;
#endif

        internal const string FILE_NAME = "Statuses.bin";

        internal const byte REFUSES_HEALING = 1;
        internal const byte STOPS_CASTING   = 2;

        /// <summary>Where a player reads the file: a path, or on Android and WebGL a URL.</summary>
        internal static string Location => Path.Combine(Application.streamingAssetsPath, FILE_NAME);

        /// <summary>The statuses, in the file's order, with their icons.</summary>
        internal static StatusDefinition[] Read(byte[] file, out DeclaredIcons icons)
        {
            using MemoryStream stream = new MemoryStream(file, false);
            using BinaryReader reader = new BinaryReader(stream);

            // The format's version, which only the editor checks: a build check refuses a file it did not write.
            ushort version = reader.ReadUInt16();

#if UNITY_EDITOR
            if (version != VERSION)
            {
                throw new InvalidDataException($"The status file was written in format {version}, where this framework reads {VERSION}. Export the statuses again from the Status Database's inspector");
            }
#endif

            // The description's length, which only the build check reads.
            reader.ReadInt32();

            icons = DatabaseFile.ReadIcons(reader);

            StatusDefinition[] statuses = new StatusDefinition[icons.Count];

            for (int i = 0; i < statuses.Length; i++)
            {
                ulong status      = reader.ReadUInt64();
                ulong nameKey     = reader.ReadUInt64();
                byte  flags       = reader.ReadByte();
                float walkSeconds = reader.ReadSingle();
                int   walkAmount  = reader.ReadInt32();
                int   walkPercent = reader.ReadInt32();
                ulong walkSound   = reader.ReadUInt64();

                bool refusesHealing = (flags & REFUSES_HEALING) != 0;
                bool stopsCasting   = (flags & STOPS_CASTING)   != 0;

                statuses[i] = new StatusDefinition(status, nameKey, refusesHealing, stopsCasting, walkSeconds, walkAmount, walkPercent, walkSound);
            }

            DatabaseFile.ReadIconImages(reader, icons);

            return statuses;
        }
    }
}
