using System.IO;
using UnityEngine;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// How the Class Database's export writes the game's classes to StreamingAssets, and how a player reads them back.
    /// Little endian throughout: a version, then the description's length and the description, from which the build check
    /// tells a stale file: each class's name, its last level, and all the experience each level takes, from the second.
    /// </summary>
    internal static class ClassFile
    {
#if UNITY_EDITOR
        internal const ushort VERSION = 1;
#endif

        internal const string FILE_NAME = "Classes.bin";

        /// <summary>Where a player reads the file: a path, or on Android and WebGL a URL.</summary>
        internal static string Location => Path.Combine(Application.streamingAssetsPath, FILE_NAME);

        /// <summary>The classes, in the file's order.</summary>
        internal static ClassDefinition[] Read(byte[] file)
        {
            using MemoryStream stream = new MemoryStream(file, false);
            using BinaryReader reader = new BinaryReader(stream);

            // The format's version, which only the editor checks: a build check refuses a file it did not write.
            ushort version = reader.ReadUInt16();

#if UNITY_EDITOR
            if (version != VERSION)
            {
                throw new InvalidDataException($"The class file was written in format {version}, where this framework reads {VERSION}. Export the classes again from the Class Database's inspector");
            }
#endif

            // The description's length, which only the build check reads.
            reader.ReadInt32();

            ClassDefinition[] classes = new ClassDefinition[reader.ReadUInt16()];

            for (int i = 0; i < classes.Length; i++)
            {
                ulong  name   = reader.ReadUInt64();
                uint[] totals = new uint[reader.ReadUInt16() - 1];

                for (int level = 0; level < totals.Length; level++)
                {
                    totals[level] = reader.ReadUInt32();
                }

                classes[i] = new ClassDefinition(name, totals);
            }

            return classes;
        }
    }
}
