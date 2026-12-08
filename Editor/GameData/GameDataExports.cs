using System;
using UnityEditor;

namespace RPGFramework.Core.Editor
{
    /// <summary>The project's <see cref="IGameDataExport" />s, found by type, in Export All's order.</summary>
    internal static class GameDataExports
    {
        /// <summary>
        /// One of each export in the project, in order. A type without a public parameterless constructor is skipped, as
        /// the window cannot make one.
        /// </summary>
        internal static IGameDataExport[] Find()
        {
            TypeCache.TypeCollection types = TypeCache.GetTypesDerivedFrom<IGameDataExport>();

            int count = 0;

            for (int i = 0; i < types.Count; i++)
            {
                if (GameDataSections.CanMake(types[i]))
                {
                    count++;
                }
            }

            IGameDataExport[] exports = new IGameDataExport[count];
            int               next    = 0;

            for (int i = 0; i < types.Count; i++)
            {
                Type type = types[i];

                if (GameDataSections.CanMake(type))
                {
                    exports[next++] = (IGameDataExport)Activator.CreateInstance(type);
                }
            }

            return Sort(exports);
        }

        /// <summary>The exports in Export All's order: by their order, then by tab.</summary>
        internal static IGameDataExport[] Sort(IGameDataExport[] exports)
        {
            IGameDataExport[] sorted = (IGameDataExport[])exports.Clone();

            Array.Sort(sorted, Compare);

            return sorted;
        }

        /// <summary>The exports a tab's Export runs, in order.</summary>
        internal static IGameDataExport[] OfTab(IGameDataExport[] exports, string tab)
        {
            int count = 0;

            for (int i = 0; i < exports.Length; i++)
            {
                if (exports[i].Tab == tab)
                {
                    count++;
                }
            }

            IGameDataExport[] ofTab = new IGameDataExport[count];
            int               next  = 0;

            for (int i = 0; i < exports.Length; i++)
            {
                if (exports[i].Tab == tab)
                {
                    ofTab[next++] = exports[i];
                }
            }

            return ofTab;
        }

        /// <summary>Whether every one of the exports holds its data as it is now.</summary>
        internal static bool AreExported(IGameDataExport[] exports)
        {
            for (int i = 0; i < exports.Length; i++)
            {
                if (!exports[i].IsExported)
                {
                    return false;
                }
            }

            return true;
        }

        private static int Compare(IGameDataExport a, IGameDataExport b)
        {
            int byOrder = a.Order.CompareTo(b.Order);

            return byOrder != 0 ? byOrder : string.CompareOrdinal(a.Tab, b.Tab);
        }
    }
}
