using System.IO;
using UnityEngine;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// How the Item Database's export writes the game's items to StreamingAssets, and how a player reads them back.
    /// Little endian throughout: a version, then the description's length and the description — the sheets, the kinds
    /// with where each icon came from, the effects with their sounds, and the items — from which the build check tells a
    /// stale file; then each kind's icon's length, and the icons' PNGs one after another.
    /// </summary>
    internal static class ItemFile
    {
#if UNITY_EDITOR
        internal const ushort VERSION = 2;
#endif

        internal const string FILE_NAME = "Items.bin";

        /// <summary>Where a player reads the file: a path, or on Android and WebGL a URL.</summary>
        internal static string Location => Path.Combine(Application.streamingAssetsPath, FILE_NAME);

        internal static ItemDatabase Read(byte[] file)
        {
            using MemoryStream stream = new MemoryStream(file, false);
            using BinaryReader reader = new BinaryReader(stream);

            // The format's version, which only the editor checks: a build check refuses a file it did not write.
            ushort version = reader.ReadUInt16();

#if UNITY_EDITOR
            if (version != VERSION)
            {
                throw new InvalidDataException($"The item file was written in format {version}, where this framework reads {VERSION}. Export the items again from the Item Database's inspector");
            }
#endif

            // The description's length, which only the build check reads.
            reader.ReadInt32();

            string[]        sheetNames = DatabaseFile.ReadSheetNames(reader);
            DeclaredIcons   kinds      = DatabaseFile.ReadIcons(reader);
            DeclaredEffects effects    = DatabaseFile.ReadEffects(reader);

            ItemDefinition[] items = new ItemDefinition[reader.ReadInt32()];

            for (int i = 0; i < items.Length; i++)
            {
                ulong item            = reader.ReadUInt64();
                ulong nameKey         = reader.ReadUInt64();
                ulong descriptionKey  = reader.ReadUInt64();
                ulong usedTextKey     = reader.ReadUInt64();
                ulong noEffectTextKey = reader.ReadUInt64();
                ulong refusedTextKey  = reader.ReadUInt64();
                ulong kind            = reader.ReadUInt64();
                uint  price           = reader.ReadUInt32();
                uint  sellPrice       = reader.ReadUInt32();
                ulong effect          = reader.ReadUInt64();
                byte  flags           = reader.ReadByte();
                long  firstArgument   = reader.ReadInt64();
                long  secondArgument  = reader.ReadInt64();

                bool       usableInMenu   = (flags & DatabaseFile.USABLE_IN_MENU)   != 0;
                bool       usableInBattle = (flags & DatabaseFile.USABLE_IN_BATTLE) != 0;
                bool       findsTarget    = (flags & DatabaseFile.FINDS_TARGET)     != 0;
                ItemTarget target         = (ItemTarget)(flags >> DatabaseFile.TARGET_SHIFT);
                int        kindOrder      = kinds.IndexOf(kind);

                items[i] = new ItemDefinition(item,
                                              nameKey,
                                              descriptionKey,
                                              usedTextKey,
                                              noEffectTextKey,
                                              refusedTextKey,
                                              kind,
                                              price,
                                              sellPrice,
                                              usableInMenu,
                                              usableInBattle,
                                              effect,
                                              target,
                                              findsTarget,
                                              firstArgument,
                                              secondArgument,
                                              i,
                                              kindOrder);
            }

            DatabaseFile.ReadIconImages(reader, kinds);

            return new ItemDatabase(sheetNames, items, kinds, effects);
        }
    }
}
