using RPGFramework.Core.Databases;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Items
{
    /// <summary>
    /// Core's <c>Camp</c>: every member it is used on to their maximum HP, the knocked out too, and rid of every status. Only
    /// where saving is allowed, unless the item's first argument, Anywhere, is ticked.
    /// </summary>
    internal sealed class CampEffect : IItemEffect
    {
        private readonly IHitPointStore    m_HitPoints;
        private readonly IStatusStore      m_Statuses;
        private readonly ISaveEnabledStore m_SaveEnabled;

        internal CampEffect(IHitPointStore hitPoints, IStatusStore statuses, ISaveEnabledStore saveEnabled)
        {
            m_HitPoints   = hitPoints;
            m_Statuses    = statuses;
            m_SaveEnabled = saveEnabled;
        }

        bool IItemEffect.CanUse(ItemDefinition item) => item.FirstArgument != 0 || m_SaveEnabled.IsSaveEnabled;

        bool IItemEffect.Changes(ItemDefinition item, int record)
        {
            return m_HitPoints.GetHitPoints(record) < m_HitPoints.GetMaxHitPoints(record) || m_Statuses.HasAnyStatus(record);
        }

        EffectResult IItemEffect.Use(ItemDefinition item, int record)
        {
            int maximum = m_HitPoints.GetMaxHitPoints(record);

            m_HitPoints.SetHitPoints(record, maximum);
            m_Statuses.ClearStatuses(record);

            return default;
        }
    }
}
