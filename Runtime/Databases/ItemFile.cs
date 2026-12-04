using System;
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
        internal const ushort VERSION = 1;
#endif

        internal const string FILE_NAME = "Items.bin";

        internal const byte USABLE_IN_MENU   = 1;
        internal const byte USABLE_IN_BATTLE = 2;
        internal const byte FINDS_TARGET     = 4;

        // The item's target, an ItemTarget, in the flags' top four bits.
        internal const int TARGET_SHIFT = 4;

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

            string[] sheetNames = new string[reader.ReadUInt16()];

            for (int i = 0; i < sheetNames.Length; i++)
            {
                sheetNames[i] = reader.ReadString();
            }

            int          kindCount     = reader.ReadUInt16();
            ulong[]      kinds         = new ulong[kindCount];
            float[]      pixelsPerUnit = new float[kindCount];
            FilterMode[] filterModes   = new FilterMode[kindCount];

            for (int i = 0; i < kindCount; i++)
            {
                kinds[i] = reader.ReadUInt64();

                // Where the icon came from, which only the build check reads.
                reader.ReadUInt64();

                pixelsPerUnit[i] = reader.ReadSingle();
                filterModes[i]   = (FilterMode)reader.ReadByte();
            }

            int     effectCount  = reader.ReadUInt16();
            ulong[] effects      = new ulong[effectCount];
            ulong[] effectSounds = new ulong[effectCount];

            for (int i = 0; i < effectCount; i++)
            {
                effects[i]      = reader.ReadUInt64();
                effectSounds[i] = reader.ReadUInt64();
            }

            ItemDefinition[] items = new ItemDefinition[reader.ReadInt32()];

            for (int i = 0; i < items.Length; i++)
            {
                ulong item           = reader.ReadUInt64();
                ulong nameKey        = reader.ReadUInt64();
                ulong descriptionKey = reader.ReadUInt64();
                ulong kind           = reader.ReadUInt64();
                ulong effect         = reader.ReadUInt64();
                byte  flags          = reader.ReadByte();
                long  firstArgument  = reader.ReadInt64();
                long  secondArgument = reader.ReadInt64();

                bool       usableInMenu   = (flags & USABLE_IN_MENU)   != 0;
                bool       usableInBattle = (flags & USABLE_IN_BATTLE) != 0;
                bool       findsTarget    = (flags & FINDS_TARGET)     != 0;
                ItemTarget target         = (ItemTarget)(flags >> TARGET_SHIFT);
                int        kindOrder      = Array.IndexOf(kinds, kind);

                items[i] = new ItemDefinition(item, nameKey, descriptionKey, kind, usableInMenu, usableInBattle, effect, target, findsTarget, firstArgument, secondArgument, i, kindOrder);
            }

            int[] imageLengths = new int[kindCount];

            for (int i = 0; i < kindCount; i++)
            {
                imageLengths[i] = reader.ReadInt32();
            }

            ItemKind[] itemKinds = new ItemKind[kindCount];

            for (int i = 0; i < kindCount; i++)
            {
                byte[] image = reader.ReadBytes(imageLengths[i]);

                itemKinds[i] = new ItemKind(kinds[i], image, pixelsPerUnit[i], filterModes[i]);
            }

            return new ItemDatabase(sheetNames, items, itemKinds, effects, effectSounds);
        }
    }
}
