using System;
using UnityEditor;

namespace RPGFramework.Core.Editor
{
    /// <summary>One tab of the Game Data window: its name and its sections, in order.</summary>
    internal sealed class GameDataTab
    {
        private readonly string             m_Name;
        private readonly IGameDataSection[] m_Sections;

        internal GameDataTab(string name, IGameDataSection[] sections)
        {
            m_Name     = name;
            m_Sections = sections;
        }

        internal string Name => m_Name;

        internal IGameDataSection[] Sections => m_Sections;
    }

    /// <summary>The project's <see cref="IGameDataSection" />s, found by type and arranged into tabs.</summary>
    internal static class GameDataSections
    {
        /// <summary>
        /// One of each section in the project. A type without a public parameterless constructor is skipped, as the
        /// window cannot make one.
        /// </summary>
        internal static IGameDataSection[] Find()
        {
            TypeCache.TypeCollection types = TypeCache.GetTypesDerivedFrom<IGameDataSection>();

            int count = 0;

            for (int i = 0; i < types.Count; i++)
            {
                if (CanMake(types[i]))
                {
                    count++;
                }
            }

            IGameDataSection[] sections = new IGameDataSection[count];
            int                next     = 0;

            for (int i = 0; i < types.Count; i++)
            {
                Type type = types[i];

                if (CanMake(type))
                {
                    sections[next++] = (IGameDataSection)Activator.CreateInstance(type);
                }
            }

            return sections;
        }

        /// <summary>
        /// The sections gathered by the tab they name: each tab's sections in order, and the tabs in the order of their
        /// first sections.
        /// </summary>
        internal static GameDataTab[] Arrange(IGameDataSection[] sections)
        {
            IGameDataSection[] sorted = (IGameDataSection[])sections.Clone();

            Array.Sort(sorted, Compare);

            int count = 0;

            for (int i = 0; i < sorted.Length; i++)
            {
                if (IsFirstOfTab(sorted, i))
                {
                    count++;
                }
            }

            GameDataTab[] tabs = new GameDataTab[count];
            int           next = 0;

            for (int i = 0; i < sorted.Length; i++)
            {
                if (IsFirstOfTab(sorted, i))
                {
                    string name = sorted[i].Tab;

                    tabs[next++] = new GameDataTab(name, SectionsOf(sorted, name));
                }
            }

            return tabs;
        }

        /// <summary>Whether the window can make one of the type: a class with a public parameterless constructor.</summary>
        internal static bool CanMake(Type type) => !type.IsAbstract && !type.IsInterface && !type.ContainsGenericParameters && type.GetConstructor(Type.EmptyTypes) != null;

        private static int Compare(IGameDataSection a, IGameDataSection b)
        {
            int byOrder = a.Order.CompareTo(b.Order);

            if (byOrder != 0)
            {
                return byOrder;
            }

            int byTab = string.CompareOrdinal(a.Tab, b.Tab);

            return byTab != 0 ? byTab : string.CompareOrdinal(a.Title, b.Title);
        }

        private static bool IsFirstOfTab(IGameDataSection[] sorted, int index)
        {
            string name = sorted[index].Tab;

            for (int i = 0; i < index; i++)
            {
                if (sorted[i].Tab == name)
                {
                    return false;
                }
            }

            return true;
        }

        private static IGameDataSection[] SectionsOf(IGameDataSection[] sorted, string name)
        {
            int count = 0;

            for (int i = 0; i < sorted.Length; i++)
            {
                if (sorted[i].Tab == name)
                {
                    count++;
                }
            }

            IGameDataSection[] sections = new IGameDataSection[count];
            int                next     = 0;

            for (int i = 0; i < sorted.Length; i++)
            {
                if (sorted[i].Tab == name)
                {
                    sections[next++] = sorted[i];
                }
            }

            return sections;
        }
    }
}
