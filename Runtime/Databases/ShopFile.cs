using System.IO;
using UnityEngine;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// How the Shop Database's export writes every one of the game's shops to StreamingAssets, and how a player reads them
    /// back. Little endian throughout: a version, then the description's length and the description — the sheets, the
    /// trade sound, and the shops with their wares — from which the build check tells a stale file.
    /// </summary>
    internal static class ShopFile
    {
#if UNITY_EDITOR
        internal const ushort VERSION = 1;
#endif

        internal const string FILE_NAME = "Shops.bin";

        /// <summary>Where a player reads the file: a path, or on Android and WebGL a URL.</summary>
        internal static string Location => Path.Combine(Application.streamingAssetsPath, FILE_NAME);

        internal static ShopDatabase Read(byte[] file)
        {
            using MemoryStream stream = new MemoryStream(file, false);
            using BinaryReader reader = new BinaryReader(stream);

            // The format's version, which only the editor checks: a build check refuses a file it did not write.
            ushort version = reader.ReadUInt16();

#if UNITY_EDITOR
            if (version != VERSION)
            {
                throw new InvalidDataException($"The shop file was written in format {version}, where this framework reads {VERSION}. Export the shops again from the Shop Database's inspector");
            }
#endif

            // The description's length, which only the build check reads.
            reader.ReadInt32();

            string[]         sheetNames = DatabaseFile.ReadSheetNames(reader);
            ulong            tradeSound = reader.ReadUInt64();
            ShopDefinition[] shops      = new ShopDefinition[reader.ReadUInt16()];

            for (int i = 0; i < shops.Length; i++)
            {
                ulong      shop    = reader.ReadUInt64();
                ulong      nameKey = reader.ReadUInt64();
                ShopWare[] wares   = ReadWares(reader);

                shops[i] = new ShopDefinition(shop, nameKey, wares);
            }

            return new ShopDatabase(sheetNames, tradeSound, shops);
        }

        private static ShopWare[] ReadWares(BinaryReader reader)
        {
            ShopWare[] wares = new ShopWare[reader.ReadUInt16()];

            for (int i = 0; i < wares.Length; i++)
            {
                ulong    source    = reader.ReadUInt64();
                ulong    goods     = reader.ReadUInt64();
                string[] shownWhen = new string[reader.ReadUInt16()];

                for (int j = 0; j < shownWhen.Length; j++)
                {
                    shownWhen[j] = reader.ReadString();
                }

                wares[i] = new ShopWare(source, goods, shownWhen);
            }

            return wares;
        }
    }
}
