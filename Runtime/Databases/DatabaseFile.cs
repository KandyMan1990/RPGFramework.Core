using System.IO;
using UnityEngine;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// What the status, item, spell, equipment, shop and codex files share: after the version and the description's length,
    /// the sheets their keys are in; the icons the status file's statuses, the item and equipment files' kinds, and the
    /// codex file's entries and paragraphs, show, their pixels after everything else; the variables a shop's ware or a
    /// codex's paragraph is shown for; the effects the item and spell files declare with their sounds, and each entry's
    /// flags — where it can be used, whether choosing whom finds a member it would change, and whom it is used on.
    /// </summary>
    internal static class DatabaseFile
    {
        internal const byte USABLE_IN_MENU   = 1;
        internal const byte USABLE_IN_BATTLE = 2;
        internal const byte FINDS_TARGET     = 4;

        // The entry's target, an ItemTarget, in the flags' top four bits.
        internal const int TARGET_SHIFT = 4;

        /// <summary>The hash of each sheet's name.</summary>
        internal static ulong[] ReadSheets(BinaryReader reader)
        {
            ulong[] sheets = new ulong[reader.ReadUInt16()];

            for (int i = 0; i < sheets.Length; i++)
            {
                sheets[i] = reader.ReadUInt64();
            }

            return sheets;
        }

        /// <summary>The names of the Bool variables that must all hold for something to be shown; none for always.</summary>
        internal static string[] ReadShownWhen(BinaryReader reader) => ReadStrings(reader);

        /// <summary>The hash of each name an icon belongs to, and how it is made; the icons' pixels come after everything else.</summary>
        internal static DeclaredIcons ReadIcons(BinaryReader reader)
        {
            int          count         = reader.ReadUInt16();
            ulong[]      names         = new ulong[count];
            float[]      pixelsPerUnit = new float[count];
            FilterMode[] filterModes   = new FilterMode[count];

            for (int i = 0; i < count; i++)
            {
                names[i] = reader.ReadUInt64();

                // Where the icon came from, which only the build check reads.
                reader.ReadUInt64();

                pixelsPerUnit[i] = reader.ReadSingle();
                filterModes[i]   = (FilterMode)reader.ReadByte();
            }

            return new DeclaredIcons(names, pixelsPerUnit, filterModes);
        }

        /// <summary>Each icon's length, then the icons' PNGs one after another, at the file's end.</summary>
        internal static void ReadIconImages(BinaryReader reader, DeclaredIcons icons)
        {
            int[] lengths = new int[icons.Count];

            for (int i = 0; i < lengths.Length; i++)
            {
                lengths[i] = reader.ReadInt32();
            }

            for (int i = 0; i < lengths.Length; i++)
            {
                icons.SetImage(i, reader.ReadBytes(lengths[i]));
            }
        }

        internal static DeclaredEffects ReadEffects(BinaryReader reader)
        {
            int     count   = reader.ReadUInt16();
            ulong[] effects = new ulong[count];
            ulong[] sounds  = new ulong[count];

            for (int i = 0; i < count; i++)
            {
                effects[i] = reader.ReadUInt64();
                sounds[i]  = reader.ReadUInt64();
            }

            return new DeclaredEffects(effects, sounds);
        }

        private static string[] ReadStrings(BinaryReader reader)
        {
            string[] strings = new string[reader.ReadUInt16()];

            for (int i = 0; i < strings.Length; i++)
            {
                strings[i] = reader.ReadString();
            }

            return strings;
        }
    }
}
