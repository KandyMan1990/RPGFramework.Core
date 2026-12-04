using RPGFramework.Core.Databases;
using RPGFramework.Core.Store;
using Unity.Mathematics;

namespace RPGFramework.Core.Items
{
    /// <summary>
    /// Core's <c>Heal</c>: a standing member's HP rises by the item's first argument, an amount, and its second, a
    /// percentage of their maximum, together, to the maximum. A knocked-out member is not changed.
    /// </summary>
    internal sealed class HealEffect : IItemEffect
    {
        private const long PERCENT = 100;

        private readonly IHitPointStore m_HitPoints;

        internal HealEffect(IHitPointStore hitPoints)
        {
            m_HitPoints = hitPoints;
        }

        bool IItemEffect.CanUse(ItemDefinition item) => true;

        bool IItemEffect.Changes(ItemDefinition item, int record)
        {
            int hitPoints = m_HitPoints.GetHitPoints(record);

            return hitPoints > 0 && hitPoints < m_HitPoints.GetMaxHitPoints(record);
        }

        byte IItemEffect.Use(ItemDefinition item, int record)
        {
            long maximum   = m_HitPoints.GetMaxHitPoints(record);
            long healed    = m_HitPoints.GetHitPoints(record) + item.FirstArgument + maximum * item.SecondArgument / PERCENT;
            long hitPoints = math.min(healed, maximum);

            m_HitPoints.SetHitPoints(record, (int)hitPoints);

            return 0;
        }
    }
}
