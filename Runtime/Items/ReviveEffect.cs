using RPGFramework.Core.Databases;
using RPGFramework.Core.Spells;
using RPGFramework.Core.Store;
using Unity.Mathematics;

namespace RPGFramework.Core.Items
{
    /// <summary>
    /// Core's <c>Revive</c>, for an item or a spell: a knocked-out member rises with a share of their maximum HP, its first
    /// argument out of its second — 1 of 8, 1 of 1 for all of it — and at least 1, rid of every status. A standing member
    /// is not changed, and who casts it makes no difference.
    /// </summary>
    internal sealed class ReviveEffect : IItemEffect, ISpellEffect
    {
        private readonly IHitPointStore m_HitPoints;
        private readonly IStatusStore   m_Statuses;

        internal ReviveEffect(IHitPointStore hitPoints, IStatusStore statuses)
        {
            m_HitPoints = hitPoints;
            m_Statuses  = statuses;
        }

        bool IItemEffect.CanUse(ItemDefinition item) => true;

        bool IItemEffect.Changes(ItemDefinition item, int record) => Changes(record);

        EffectResult IItemEffect.Use(ItemDefinition item, int record) => Revive(record, item.FirstArgument, item.SecondArgument);

        bool ISpellEffect.CanCast(SpellDefinition spell) => true;

        bool ISpellEffect.Changes(SpellDefinition spell, int caster, int record) => Changes(record);

        EffectResult ISpellEffect.Cast(SpellDefinition spell, int caster, int record) => Revive(record, spell.FirstArgument, spell.SecondArgument);

        private bool Changes(int record) => m_HitPoints.GetHitPoints(record) == 0;

        private EffectResult Revive(int record, long share, long of)
        {
            long maximum   = m_HitPoints.GetMaxHitPoints(record);
            long revived   = maximum * share / of;
            long hitPoints = math.clamp(revived, 1L, maximum);

            m_HitPoints.SetHitPoints(record, (int)hitPoints);
            m_Statuses.ClearStatuses(record);

            return default;
        }
    }
}
