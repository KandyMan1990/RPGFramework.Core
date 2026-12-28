using System.Collections.Generic;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Statuses;
using RPGFramework.Core.Store;
#if UNITY_EDITOR
using UnityEngine;
#endif

namespace RPGFramework.Core.Spells
{
    /// <summary>
    /// The rules of casting a spell, whatever casts it: whether the menu can cast it now, whether it would change a member,
    /// and casting it, which the caster pays for once when it changed anything. What it changes is its effect's: Core's
    /// own <c>Heal</c>, <c>Revive</c> and <c>Cure</c>, over the <see cref="IHitPointStore" /> and the
    /// <see cref="IStatusStore" />, or the game's code in its <see cref="ISpellEffectDatabase" />; what the caster can cast, and paying, is the game's
    /// <see cref="ISpellProvider" />'s. Core binds it.
    /// </summary>
    public interface ISpellCastService
    {
        /// <summary>
        /// Whether the member in this roster record can cast the spell in this place of their list from the menu now: it
        /// can be cast in the menu, the game has its effect, the effect allows it, no status they have stops them casting,
        /// and the provider allows it.
        /// </summary>
        bool CanCastInMenu(SpellDefinition spell, int caster, int place);

        /// <summary>Whether the caster in this roster record casting the spell on the member in that one would change anything; false where the game has no code for its effect.</summary>
        bool Changes(SpellDefinition spell, int caster, int record);

        /// <summary>
        /// Casts the spell in this place of the caster's list on each of these roster records it would change, or once on no
        /// one for a spell whose target is <see cref="ItemTarget.None" />, and has the caster pay for it once if it was
        /// cast. Whether it can be cast now is for the caller to have asked first; a spell whose effect the game has no
        /// code for is not cast. The outcome and the numbers are the first an effect answered.
        /// </summary>
        SpellCastResult Cast(SpellDefinition spell, int caster, int place, int[] records);
    }

    internal sealed class SpellCastService : ISpellCastService
    {
        private readonly ISpellEffectDatabase                     m_EffectDatabase;
        private readonly IReadOnlyDictionary<ulong, ISpellEffect> m_CoreEffects;
        private readonly ISpellProvider                           m_Provider;
        private readonly StatusRules                              m_Rules;

#if UNITY_EDITOR
        // Authoring only: each effect a spell names that the game has no code for, logged the first time it is asked.
        private readonly HashSet<ulong> m_Unbound;
#endif

        internal SpellCastService(ISpellEffectDatabase effectDatabase, ISpellProvider provider, IHitPointStore hitPoints, IStatusDatabase statusDatabase, IStatusStore statuses)
        {
            StatusRules      rules       = new StatusRules(statusDatabase, statuses);
            CoreSpellEffects coreEffects = new CoreSpellEffects(hitPoints, statuses, rules);

            m_EffectDatabase = effectDatabase;
            m_CoreEffects    = coreEffects.Effects;
            m_Provider       = provider;
            m_Rules          = rules;
#if UNITY_EDITOR
            m_Unbound = new HashSet<ulong>();
            WarnOfCoresNames();
#endif
        }

        bool ISpellCastService.CanCastInMenu(SpellDefinition spell, int caster, int place)
        {
            return spell.UsableInMenu                                 &&
                   TryGetEffect(spell, out ISpellEffect effect)       &&
                   effect.CanCast(spell)                              &&
                   !m_Rules.StopsCasting(caster)                      &&
                   m_Provider.CanCast(caster, place);
        }

        bool ISpellCastService.Changes(SpellDefinition spell, int caster, int record)
        {
            return TryGetEffect(spell, out ISpellEffect effect) && effect.Changes(spell, caster, record);
        }

        SpellCastResult ISpellCastService.Cast(SpellDefinition spell, int caster, int place, int[] records)
        {
            EffectResults results = new EffectResults(spell.FirstArgument, spell.SecondArgument);

            if (!TryGetEffect(spell, out ISpellEffect effect))
            {
                return ResultOf(results);
            }

            if (spell.Target == ItemTarget.None)
            {
                results.Add(effect.Cast(spell, caster, -1));
            }
            else
            {
                for (int i = 0; i < records.Length; i++)
                {
                    if (effect.Changes(spell, caster, records[i]))
                    {
                        results.Add(effect.Cast(spell, caster, records[i]));
                    }
                }
            }

            if (results.Any)
            {
                m_Provider.Spend(caster, place);
            }

            return ResultOf(results);
        }

        private static SpellCastResult ResultOf(EffectResults results)
        {
            return new SpellCastResult(results.Any, results.Outcome, results.FirstAmount, results.SecondAmount);
        }

        private bool TryGetEffect(SpellDefinition spell, out ISpellEffect effect)
        {
            if (m_CoreEffects.TryGetValue(spell.Effect, out effect))
            {
                return true;
            }

            IReadOnlyDictionary<ulong, ISpellEffect> effects = m_EffectDatabase.Effects;
            bool                                     bound   = effects.TryGetValue(spell.Effect, out effect);

#if UNITY_EDITOR
            if (!bound && spell.Effect != 0 && m_Unbound.Add(spell.Effect))
            {
                Debug.LogWarning($"A spell's effect, 0x{spell.Effect:X16}, has no code in the game's {nameof(ISpellEffectDatabase)}, so every spell naming it is refused: bind an {nameof(ISpellEffect)} under its name");
            }
#endif

            return bound;
        }

#if UNITY_EDITOR
        private void WarnOfCoresNames()
        {
            IReadOnlyDictionary<ulong, ISpellEffect> effects = m_EffectDatabase.Effects;

            foreach (ulong name in m_CoreEffects.Keys)
            {
                if (effects.ContainsKey(name))
                {
                    Debug.LogWarning($"The game's {nameof(ISpellEffectDatabase)} holds code for one of Core's effects, 0x{name:X16}, which Core's own answers: give the game's effect a name of its own");
                }
            }
        }
#endif
    }
}
