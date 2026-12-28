using System.Collections.Generic;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Statuses
{
    /// <summary>What a member's statuses stop outside a battle, as each status's boxes say.</summary>
    internal sealed class StatusRules
    {
        private readonly IStatusDatabase m_Database;
        private readonly IStatusStore    m_Statuses;

        internal StatusRules(IStatusDatabase database, IStatusStore statuses)
        {
            m_Database = database;
            m_Statuses = statuses;
        }

        /// <summary>Whether a status the member has refuses healing.</summary>
        internal bool RefusesHealing(int record)
        {
            IReadOnlyList<StatusDefinition> statuses = m_Database.Statuses;

            for (int i = 0; i < statuses.Count; i++)
            {
                if (statuses[i].RefusesHealing && m_Statuses.HasStatus(record, statuses[i].Status))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Whether a status the member has stops them casting.</summary>
        internal bool StopsCasting(int record)
        {
            IReadOnlyList<StatusDefinition> statuses = m_Database.Statuses;

            for (int i = 0; i < statuses.Count; i++)
            {
                if (statuses[i].StopsCasting && m_Statuses.HasStatus(record, statuses[i].Status))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
