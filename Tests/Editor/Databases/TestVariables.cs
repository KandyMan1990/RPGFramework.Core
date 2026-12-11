using RPGFramework.Core.Editor;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Tests.Memory;
using UnityEditor;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>A variable map held in memory, a byte for each name in its bank, and its list as the map's inspector shows it.</summary>
    internal static class TestVariables
    {
        internal static VariableMapAsset Map(params string[] persistent) => Map(persistent, MemoryBank.Persistent);

        internal static VariableMapAsset Map(string[] names, MemoryBank bank)
        {
            VariableMapAsset map = MapAuthoring.Empty();

            for (int i = 0; i < names.Length; i++)
            {
                map.Allocate(names[i], bank, VariableWidth.Byte, 1, string.Empty, 0);
            }

            return map;
        }

        internal static EntryListView List(VariableMapAsset map, IConfirmDialog dialog, params IVariableReaders[] readers)
        {
            MapVariables  variables = new MapVariables(new SerializedObject(map), readers);
            EntryListView list      = new EntryListView(variables, new FakeClipboard(), dialog);

            list.AddFilter(variables);

            return list;
        }

        /// <summary>The filter's choice showing <paramref name="bank" />, after All.</summary>
        internal static int Choice(MemoryBank bank) => (int)bank + 1;
    }
}
