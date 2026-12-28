using System;
using System.Collections.Generic;
using UnityEditor;

namespace RPGFramework.Core.Editor
{
    /// <summary>The statuses a script or a picker can name, for anything that stores a status's name hash.</summary>
    public interface IStatusNames
    {
        /// <summary>Every status in the project's status database, each once, sorted.</summary>
        IReadOnlyList<string> Names { get; }

        /// <summary>
        /// Those of them that outlast a battle, sorted: what a script or a new game can give someone, as the rest are only
        /// ever a battle's.
        /// </summary>
        IReadOnlyList<string> Lasting { get; }

        /// <summary>Those that outlast a battle and have no icon, sorted: a menu showing icons alone has nothing to show for one.</summary>
        IReadOnlyList<string> LastingWithoutIcon { get; }
    }

    /// <summary><see cref="IStatusNames" /> read from the project's status database as it is made.</summary>
    public sealed class StatusNames : IStatusNames
    {
        private readonly List<string> m_Names;
        private readonly List<string> m_Lasting;
        private readonly List<string> m_LastingWithoutIcon;

        public StatusNames()
        {
            m_Names              = new List<string>();
            m_Lasting            = new List<string>();
            m_LastingWithoutIcon = new List<string>();

            string[] paths = StatusExport.ProjectDatabasePaths();

            for (int i = 0; i < paths.Length; i++)
            {
                StatusDatabaseAsset database = AssetDatabase.LoadAssetAtPath<StatusDatabaseAsset>(paths[i]);

                if (database == null)
                {
                    continue;
                }

                IReadOnlyList<StatusEntry> statuses = database.Statuses;

                for (int j = 0; j < statuses.Count; j++)
                {
                    string name = statuses[j].Name;

                    if (string.IsNullOrEmpty(name) || m_Names.Contains(name))
                    {
                        continue;
                    }

                    m_Names.Add(name);

                    if (statuses[j].EndsWithTheBattle)
                    {
                        continue;
                    }

                    m_Lasting.Add(name);

                    if (statuses[j].Icon == null)
                    {
                        m_LastingWithoutIcon.Add(name);
                    }
                }
            }

            m_Names.Sort(StringComparer.Ordinal);
            m_Lasting.Sort(StringComparer.Ordinal);
            m_LastingWithoutIcon.Sort(StringComparer.Ordinal);
        }

        IReadOnlyList<string> IStatusNames.Names => m_Names;

        IReadOnlyList<string> IStatusNames.Lasting => m_Lasting;

        IReadOnlyList<string> IStatusNames.LastingWithoutIcon => m_LastingWithoutIcon;
    }
}
