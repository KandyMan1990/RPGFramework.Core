using System.IO;
using UnityEngine;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// How the Equipment Database's export writes the game's equipment to StreamingAssets, and how a player reads it back.
    /// Little endian throughout: a version, then the description's length and the description — the sheets, the kinds
    /// with where each icon came from, the slots and the pieces — from which the build check tells a stale file; then each
    /// kind's icon's length, and the icons' PNGs one after another.
    /// </summary>
    internal static class EquipmentFile
    {
#if UNITY_EDITOR
        internal const ushort VERSION = 1;
#endif

        internal const string FILE_NAME = "Equipment.bin";

        /// <summary>Where a player reads the file: a path, or on Android and WebGL a URL.</summary>
        internal static string Location => Path.Combine(Application.streamingAssetsPath, FILE_NAME);

        internal static EquipmentDatabase Read(byte[] file)
        {
            using MemoryStream stream = new MemoryStream(file, false);
            using BinaryReader reader = new BinaryReader(stream);

            // The format's version, which only the editor checks: a build check refuses a file it did not write.
            ushort version = reader.ReadUInt16();

#if UNITY_EDITOR
            if (version != VERSION)
            {
                throw new InvalidDataException($"The equipment file was written in format {version}, where this framework reads {VERSION}. Export the equipment again from the Equipment Database's inspector");
            }
#endif

            // The description's length, which only the build check reads.
            reader.ReadInt32();

            string[]      sheetNames = DatabaseFile.ReadSheetNames(reader);
            DeclaredIcons kinds      = DatabaseFile.ReadIcons(reader);

            EquipSlotDefinition[] slots = new EquipSlotDefinition[reader.ReadUInt16()];

            for (int i = 0; i < slots.Length; i++)
            {
                ulong   slot       = reader.ReadUInt64();
                ulong   nameKey    = reader.ReadUInt64();
                bool    canBeEmpty = reader.ReadBoolean();
                ulong   sound      = reader.ReadUInt64();
                ulong[] taken      = ReadHashes(reader);

                slots[i] = new EquipSlotDefinition(slot, nameKey, taken, canBeEmpty, sound);
            }

            EquipmentDefinition[] pieces = new EquipmentDefinition[reader.ReadInt32()];

            for (int i = 0; i < pieces.Length; i++)
            {
                ulong   piece          = reader.ReadUInt64();
                ulong   nameKey        = reader.ReadUInt64();
                ulong   descriptionKey = reader.ReadUInt64();
                ulong   kind           = reader.ReadUInt64();
                uint    price          = reader.ReadUInt32();
                uint    sellPrice      = reader.ReadUInt32();
                ulong[] wornBy         = ReadHashes(reader);

                pieces[i] = new EquipmentDefinition(piece, nameKey, descriptionKey, kind, price, sellPrice, wornBy);
            }

            DatabaseFile.ReadIconImages(reader, kinds);

            return new EquipmentDatabase(sheetNames, slots, pieces, kinds);
        }

        private static ulong[] ReadHashes(BinaryReader reader)
        {
            ulong[] hashes = new ulong[reader.ReadUInt16()];

            for (int i = 0; i < hashes.Length; i++)
            {
                hashes[i] = reader.ReadUInt64();
            }

            return hashes;
        }
    }
}
