using System;
using System.Collections.Generic;

namespace RPGFramework.Core.Editor
{
    /// <summary>One of Core's databases' entries as goods: their names sorted, each once, and what each costs.</summary>
    internal sealed class PricedEntries
    {
        private readonly IReadOnlyList<IGoodsEntry> m_Entries;
        private readonly List<string>               m_Names;

        internal PricedEntries(IReadOnlyList<IGoodsEntry> entries)
        {
            m_Entries = entries;
            m_Names   = new List<string>(entries.Count);

            for (int i = 0; i < entries.Count; i++)
            {
                string name = entries[i].Name;

                if (!string.IsNullOrEmpty(name) && !m_Names.Contains(name))
                {
                    m_Names.Add(name);
                }
            }

            m_Names.Sort(StringComparer.Ordinal);
        }

        internal IReadOnlyList<string> Names => m_Names;

        internal uint PriceOf(string name)
        {
            for (int i = 0; i < m_Entries.Count; i++)
            {
                if (m_Entries[i].Name == name)
                {
                    return m_Entries[i].Price;
                }
            }

            return 0;
        }
    }
}
