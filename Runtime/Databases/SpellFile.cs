using System.IO;
using UnityEngine;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// How the Spell Database's export writes the game's spells to StreamingAssets, and how a player reads them back.
    /// Little endian throughout: a version, then the description's length and the description — the sheets, the effects
    /// with their sounds, and the spells — from which the build check tells a stale file.
    /// </summary>
    internal static class SpellFile
    {
#if UNITY_EDITOR
        internal const ushort VERSION = 2;
#endif

        internal const string FILE_NAME = "Spells.bin";

        /// <summary>Where a player reads the file: a path, or on Android and WebGL a URL.</summary>
        internal static string Location => Path.Combine(Application.streamingAssetsPath, FILE_NAME);

        internal static SpellDatabase Read(byte[] file)
        {
            using MemoryStream stream = new MemoryStream(file, false);
            using BinaryReader reader = new BinaryReader(stream);

            // The format's version, which only the editor checks: a build check refuses a file it did not write.
            ushort version = reader.ReadUInt16();

#if UNITY_EDITOR
            if (version != VERSION)
            {
                throw new InvalidDataException($"The spell file was written in format {version}, where this framework reads {VERSION}. Export the spells again from the Spell Database's inspector");
            }
#endif

            // The description's length, which only the build check reads.
            reader.ReadInt32();

            string[]        sheetNames = DatabaseFile.ReadSheetNames(reader);
            DeclaredEffects effects    = DatabaseFile.ReadEffects(reader);

            SpellDefinition[] spells = new SpellDefinition[reader.ReadInt32()];

            for (int i = 0; i < spells.Length; i++)
            {
                ulong spell           = reader.ReadUInt64();
                ulong nameKey         = reader.ReadUInt64();
                ulong descriptionKey  = reader.ReadUInt64();
                ulong usedTextKey     = reader.ReadUInt64();
                ulong noEffectTextKey = reader.ReadUInt64();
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

                spells[i] = new SpellDefinition(spell,
                                                nameKey,
                                                descriptionKey,
                                                usedTextKey,
                                                noEffectTextKey,
                                                price,
                                                sellPrice,
                                                usableInMenu,
                                                usableInBattle,
                                                effect,
                                                target,
                                                findsTarget,
                                                firstArgument,
                                                secondArgument,
                                                i);
            }

            return new SpellDatabase(sheetNames, spells, effects);
        }
    }
}
