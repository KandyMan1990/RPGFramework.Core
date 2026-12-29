using System.IO;
using UnityEngine;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// How the Character Database's export writes the game's characters to StreamingAssets, and how a player reads them back.
    /// Little endian throughout: a version, then the description's length and the description — each character's name with
    /// where their portrait came from, then the characters — from which the build check tells a stale file; then each
    /// portrait's length, and the portraits' PNGs one after another. The characters and their portraits are read apart, as
    /// the game keeps the first and only a menu wants the second.
    /// </summary>
    internal static class CharacterFile
    {
#if UNITY_EDITOR
        internal const ushort VERSION = 1;
#endif

        internal const string FILE_NAME = "Characters.bin";

        /// <summary>Where a player reads the file: a path, or on Android and WebGL a URL.</summary>
        internal static string Location => Path.Combine(Application.streamingAssetsPath, FILE_NAME);

        /// <summary>The characters, in the file's order, each finding its portrait among those given.</summary>
        internal static CharacterDefinition[] Read(byte[] file, CharacterPortraits portraits)
        {
            using MemoryStream stream = new MemoryStream(file, false);
            using BinaryReader reader = new BinaryReader(stream);

            ReadHeader(reader);

            CharacterDefinition[] characters = new CharacterDefinition[DatabaseFile.ReadIcons(reader).Count];

            for (int i = 0; i < characters.Length; i++)
            {
                ulong character = reader.ReadUInt64();
                ulong nameKey   = reader.ReadUInt64();
                ulong nameSheet = reader.ReadUInt64();
                ulong className = reader.ReadUInt64();

                characters[i] = new CharacterDefinition(character, nameKey, nameSheet, className, portraits);
            }

            return characters;
        }

        /// <summary>The characters' portraits alone.</summary>
        internal static DeclaredIcons ReadPortraits(byte[] file)
        {
            using MemoryStream stream = new MemoryStream(file, false);
            using BinaryReader reader = new BinaryReader(stream);

            int           description = ReadHeader(reader);
            long          images      = stream.Position + description;
            DeclaredIcons portraits   = DatabaseFile.ReadIcons(reader);

            stream.Position = images;

            DatabaseFile.ReadIconImages(reader, portraits);

            return portraits;
        }

        // The description's length.
        private static int ReadHeader(BinaryReader reader)
        {
            // The format's version, which only the editor checks: a build check refuses a file it did not write.
            ushort version = reader.ReadUInt16();

#if UNITY_EDITOR
            if (version != VERSION)
            {
                throw new InvalidDataException($"The character file was written in format {version}, where this framework reads {VERSION}. Export the characters again from the Character Database's inspector");
            }
#endif

            return reader.ReadInt32();
        }
    }
}
