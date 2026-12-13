using System.IO;
using UnityEngine;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// What the item, spell, equipment and shop files share: after the version and the description's length, the sheets
    /// their keys are in; the kinds the item and equipment files declare, with their icons after everything else; the effects
    /// the item and spell files declare with their sounds, and each entry's flags — where it can be used, whether
    /// choosing whom finds a member it would change, and whom it is used on.
    /// </summary>
    internal static class DatabaseFile
    {
        internal const byte USABLE_IN_MENU   = 1;
        internal const byte USABLE_IN_BATTLE = 2;
        internal const byte FINDS_TARGET     = 4;

        // The entry's target, an ItemTarget, in the flags' top four bits.
        internal const int TARGET_SHIFT = 4;

        internal static string[] ReadSheetNames(BinaryReader reader)
        {
            string[] sheetNames = new string[reader.ReadUInt16()];

            for (int i = 0; i < sheetNames.Length; i++)
            {
                sheetNames[i] = reader.ReadString();
            }

            return sheetNames;
        }

        /// <summary>Each kind's name hash, and how its icon is made; the icons' pixels come after everything else.</summary>
        internal static DeclaredKinds ReadKinds(BinaryReader reader)
        {
            int          count         = reader.ReadUInt16();
            ulong[]      kinds         = new ulong[count];
            float[]      pixelsPerUnit = new float[count];
            FilterMode[] filterModes   = new FilterMode[count];

            for (int i = 0; i < count; i++)
            {
                kinds[i] = reader.ReadUInt64();

                // Where the icon came from, which only the build check reads.
                reader.ReadUInt64();

                pixelsPerUnit[i] = reader.ReadSingle();
                filterModes[i]   = (FilterMode)reader.ReadByte();
            }

            return new DeclaredKinds(kinds, pixelsPerUnit, filterModes);
        }

        /// <summary>Each kind's icon's length, then the icons' PNGs one after another, at the file's end.</summary>
        internal static void ReadKindIcons(BinaryReader reader, DeclaredKinds kinds)
        {
            int[] lengths = new int[kinds.Count];

            for (int i = 0; i < lengths.Length; i++)
            {
                lengths[i] = reader.ReadInt32();
            }

            for (int i = 0; i < lengths.Length; i++)
            {
                kinds.SetImage(i, reader.ReadBytes(lengths[i]));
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
    }
}
