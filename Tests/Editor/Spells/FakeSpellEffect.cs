using System;
using System.Collections.Generic;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Spells;

namespace RPGFramework.Core.Tests.Spells
{
    /// <summary>An effect that allows or refuses being cast, changes the members in the records it is given, answers one result, and records each cast.</summary>
    internal sealed class FakeSpellEffect : ISpellEffect
    {
        private readonly bool         m_CanCast;
        private readonly int[]        m_Changes;
        private readonly EffectResult m_Result;
        private readonly List<int>    m_Casters;
        private readonly List<int>    m_Targets;

        internal FakeSpellEffect(bool canCast, int[] changes, byte outcome) : this(canCast, changes, EffectResult.FromOutcome(outcome))
        {
        }

        internal FakeSpellEffect(bool canCast, int[] changes, EffectResult result)
        {
            m_CanCast = canCast;
            m_Changes = changes;
            m_Result  = result;
            m_Casters = new List<int>();
            m_Targets = new List<int>();
        }

        /// <summary>The caster of each cast, in order.</summary>
        internal IReadOnlyList<int> Casters => m_Casters;

        /// <summary>The record each cast was on, in order; -1 for a cast on no one.</summary>
        internal IReadOnlyList<int> Targets => m_Targets;

        bool ISpellEffect.CanCast(SpellDefinition spell) => m_CanCast;

        bool ISpellEffect.Changes(SpellDefinition spell, int caster, int record) => Array.IndexOf(m_Changes, record) >= 0;

        EffectResult ISpellEffect.Cast(SpellDefinition spell, int caster, int record)
        {
            m_Casters.Add(caster);
            m_Targets.Add(record);

            return m_Result;
        }
    }
}
