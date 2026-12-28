using RPGFramework.Core.Databases;
using RPGFramework.Core.Spells;
using RPGFramework.Core.Statuses;
using RPGFramework.Core.Store;
using Unity.Mathematics;

namespace RPGFramework.Core.Items
{
    /// <summary>
    /// Core's <c>Heal</c>, for an item or a spell: a standing member's HP rises by its first argument, an amount, and its
    /// second, a percentage of their maximum, together, to the maximum. A knocked-out member is not changed, nor one with a
    /// status that refuses healing, and who casts it makes no difference.
    /// </summary>
    internal sealed class HealEffect : IItemEffect, ISpellEffect
    {
        private const long PERCENT = 100;

        private readonly IHitPointStore m_HitPoints;
        private readonly StatusRules    m_Rules;

        internal HealEffect(IHitPointStore hitPoints, StatusRules rules)
        {
            m_HitPoints = hitPoints;
            m_Rules     = rules;
        }

        bool IItemEffect.CanUse(ItemDefinition item) => true;

        bool IItemEffect.Changes(ItemDefinition item, int record) => Changes(record);

        EffectResult IItemEffect.Use(ItemDefinition item, int record) => Heal(record, item.FirstArgument, item.SecondArgument);

        bool ISpellEffect.CanCast(SpellDefinition spell) => true;

        bool ISpellEffect.Changes(SpellDefinition spell, int caster, int record) => Changes(record);

        EffectResult ISpellEffect.Cast(SpellDefinition spell, int caster, int record) => Heal(record, spell.FirstArgument, spell.SecondArgument);

        private bool Changes(int record)
        {
            int hitPoints = m_HitPoints.GetHitPoints(record);

            return hitPoints > 0 && hitPoints < m_HitPoints.GetMaxHitPoints(record) && !m_Rules.RefusesHealing(record);
        }

        private EffectResult Heal(int record, long amount, long percent)
        {
            long maximum   = m_HitPoints.GetMaxHitPoints(record);
            long healed    = m_HitPoints.GetHitPoints(record) + amount + maximum * percent / PERCENT;
            long hitPoints = math.min(healed, maximum);

            m_HitPoints.SetHitPoints(record, (int)hitPoints);

            return default;
        }
    }
}
