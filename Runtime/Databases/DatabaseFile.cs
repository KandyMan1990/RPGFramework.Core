using System.IO;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// What the item and spell files share: after the version and the description's length, the sheets their keys are
    /// in and the effects they declare with their sounds, and each entry's flags — where it can be used, whether choosing
    /// whom finds a member it would change, and whom it is used on.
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
