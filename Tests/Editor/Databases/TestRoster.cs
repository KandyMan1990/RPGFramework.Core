using System.Collections.Generic;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Tests.Memory;
using RPGFramework.Hashing;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>A map whose Roster has two records, each a character and a level, the second starting as Squall at level 7.</summary>
    internal static class TestRoster
    {
        internal const string SQUALL        = "Squall";
        internal const string LEVEL         = "Level";
        internal const int    SQUALLS       = 1;
        internal const int    SQUALLS_LEVEL = 7;

        internal static VariableMapAsset Map()
        {
            VariableMapAsset map = MapAuthoring.Empty();

            VariableRecordField[] fields =
            {
                new VariableRecordField(CoreVariables.ROSTER_CHARACTER, VariableWidth.ULong, 1, 0),
                new VariableRecordField(LEVEL, VariableWidth.Byte, 1, 1)
            };

            map.AllocateRecord(CoreVariables.ROSTER, MemoryBank.Persistent, fields, 2, string.Empty);

            MapAuthoring.AddElementDefault(map, CoreVariables.ROSTER, SQUALLS, CoreVariables.ROSTER_CHARACTER, 0, Fnv1a64.Hash(SQUALL));
            MapAuthoring.AddElementDefault(map, CoreVariables.ROSTER, SQUALLS, LEVEL, 0, SQUALLS_LEVEL);

            return map;
        }

        /// <summary>The value field a label names; null where none does.</summary>
        internal static LongField Field(VisualElement root, string label)
        {
            List<LongField> fields = root.Query<LongField>().ToList();

            for (int i = 0; i < fields.Count; i++)
            {
                if (fields[i].label == label)
                {
                    return fields[i];
                }
            }

            return null;
        }

        /// <summary>The record's own default for a field, as the map holds it; 0 where it has none.</summary>
        internal static ulong DefaultOf(VariableMapAsset map, int record, string field)
        {
            IReadOnlyList<VariableElementDefault> defaults = MapAuthoring.Named(map, CoreVariables.ROSTER).ElementDefaults;

            for (int i = 0; i < defaults.Count; i++)
            {
                if (defaults[i].Index == record && defaults[i].Field == field)
                {
                    return defaults[i].Value;
                }
            }

            return 0;
        }
    }
}
