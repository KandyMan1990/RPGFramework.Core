using System.IO;
using UnityEngine;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// How the Codex Database's export writes the game's codex to StreamingAssets, and how a player reads it back. Little
    /// endian throughout: a version, then the description's length and the description — the sheets, the categories with
    /// their arrays and their states' keys, where each entry's picture came from, and the entries — from which the build
    /// check tells a stale file; then each picture's length, and the pictures' PNGs one after another.
    /// </summary>
    internal static class CodexFile
    {
#if UNITY_EDITOR
        internal const ushort VERSION = 1;
#endif

        internal const string FILE_NAME = "Codex.bin";

        /// <summary>Where a player reads the file: a path, or on Android and WebGL a URL.</summary>
        internal static string Location => Path.Combine(Application.streamingAssetsPath, FILE_NAME);

        internal static CodexDatabase Read(byte[] file)
        {
            using MemoryStream stream = new MemoryStream(file, false);
            using BinaryReader reader = new BinaryReader(stream);

            // The format's version, which only the editor checks: a build check refuses a file it did not write.
            ushort version = reader.ReadUInt16();

#if UNITY_EDITOR
            if (version != VERSION)
            {
                throw new InvalidDataException($"The codex file was written in format {version}, where this framework reads {VERSION}. Export the codex again from the Codex Database's inspector");
            }
#endif

            // The description's length, which only the build check reads.
            reader.ReadInt32();

            string[]                  sheetNames = DatabaseFile.ReadSheetNames(reader);
            CodexCategoryDefinition[] categories = ReadCategories(reader);
            DeclaredIcons             pictures   = DatabaseFile.ReadIcons(reader);
            CodexEntryDefinition[]    entries    = new CodexEntryDefinition[reader.ReadInt32()];

            for (int i = 0; i < entries.Length; i++)
            {
                ulong  entry      = reader.ReadUInt64();
                ulong  category   = reader.ReadUInt64();
                ulong  titleKey   = reader.ReadUInt64();
                ushort element    = reader.ReadUInt16();
                byte   listedFrom = reader.ReadByte();

                CodexParagraph[] paragraphs = ReadParagraphs(reader);
                string           array      = ArrayOf(categories, category);

                entries[i] = new CodexEntryDefinition(entry, category, titleKey, array, element, listedFrom, paragraphs);
            }

            DatabaseFile.ReadIconImages(reader, pictures);

            return new CodexDatabase(sheetNames, categories, entries, pictures);
        }

        private static CodexCategoryDefinition[] ReadCategories(BinaryReader reader)
        {
            CodexCategoryDefinition[] categories = new CodexCategoryDefinition[reader.ReadUInt16()];

            for (int i = 0; i < categories.Length; i++)
            {
                ulong   category  = reader.ReadUInt64();
                string  array     = reader.ReadString();
                ulong[] stateKeys = new ulong[reader.ReadByte()];

                for (int j = 0; j < stateKeys.Length; j++)
                {
                    stateKeys[j] = reader.ReadUInt64();
                }

                categories[i] = new CodexCategoryDefinition(category, array, stateKeys);
            }

            return categories;
        }

        private static CodexParagraph[] ReadParagraphs(BinaryReader reader)
        {
            CodexParagraph[] paragraphs = new CodexParagraph[reader.ReadUInt16()];

            for (int i = 0; i < paragraphs.Length; i++)
            {
                ulong textKey = reader.ReadUInt64();
                byte  from    = reader.ReadByte();
                byte  to      = reader.ReadByte();

                paragraphs[i] = new CodexParagraph(textKey, from, to);
            }

            return paragraphs;
        }

        // The export refuses an entry naming a category the database does not declare.
        private static string ArrayOf(CodexCategoryDefinition[] categories, ulong category)
        {
            for (int i = 0; i < categories.Length; i++)
            {
                if (categories[i].Category == category)
                {
                    return categories[i].Array;
                }
            }

            return null;
        }
    }
}
