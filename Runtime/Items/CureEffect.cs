using RPGFramework.Core.Databases;
using RPGFramework.Core.Spells;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Items
{
    /// <summary>
    /// Core's <c>Cure</c>, for an item or a spell: a standing member loses the status its first argument names, by its
    /// name's hash, or every status for zero. A knocked-out member is not changed, a revive clearing theirs, and who casts
    /// it makes no difference.
    /// </summary>
    internal sealed class CureEffect : IItemEffect, ISpellEffect
    {
        private const ulong EVERY_STATUS = 0;

        private readonly IHitPointStore m_HitPoints;
        private readonly IStatusStore   m_Statuses;

        internal CureEffect(IHitPointStore hitPoints, IStatusStore statuses)
        {
            m_HitPoints = hitPoints;
            m_Statuses  = statuses;
        }

        bool IItemEffect.CanUse(ItemDefinition item) => true;

        bool IItemEffect.Changes(ItemDefinition item, int record) => Changes(record, item.FirstArgument);

        EffectResult IItemEffect.Use(ItemDefinition item, int record) => Cure(record, item.FirstArgument);

        bool ISpellEffect.CanCast(SpellDefinition spell) => true;

        bool ISpellEffect.Changes(SpellDefinition spell, int caster, int record) => Changes(record, spell.FirstArgument);

        EffectResult ISpellEffect.Cast(SpellDefinition spell, int caster, int record) => Cure(record, spell.FirstArgument);

        private bool Changes(int record, long argument)
        {
            if (m_HitPoints.GetHitPoints(record) == 0)
            {
                return false;
            }

            ulong status = unchecked((ulong)argument);

            return status == EVERY_STATUS ? m_Statuses.HasAnyStatus(record) : m_Statuses.HasStatus(record, status);
        }

        private EffectResult Cure(int record, long argument)
        {
            ulong status = unchecked((ulong)argument);

            if (status == EVERY_STATUS)
            {
                m_Statuses.ClearStatuses(record);
            }
            else
            {
                m_Statuses.SetStatus(record, status, false);
            }

            return default;
        }
    }
}
