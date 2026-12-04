using RPGFramework.Core.Databases;
using RPGFramework.Core.Store;
using Unity.Mathematics;

namespace RPGFramework.Core.Items
{
    /// <summary>
    /// Core's <c>Revive</c>: a knocked-out member rises with a share of their maximum HP, the item's first argument out of
    /// its second — 1 of 8, 1 of 1 for all of it — and at least 1. A standing member is not changed.
    /// </summary>
    internal sealed class ReviveEffect : IItemEffect
    {
        private readonly IHitPointStore m_HitPoints;

        internal ReviveEffect(IHitPointStore hitPoints)
        {
            m_HitPoints = hitPoints;
        }

        bool IItemEffect.CanUse(ItemDefinition item) => true;

        bool IItemEffect.Changes(ItemDefinition item, int record) => m_HitPoints.GetHitPoints(record) == 0;

        byte IItemEffect.Use(ItemDefinition item, int record)
        {
            long maximum   = m_HitPoints.GetMaxHitPoints(record);
            long share     = maximum * item.FirstArgument / item.SecondArgument;
            long hitPoints = math.clamp(share, 1L, maximum);

            m_HitPoints.SetHitPoints(record, (int)hitPoints);

            return 0;
        }
    }
}
