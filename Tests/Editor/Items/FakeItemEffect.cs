using System;
using System.Collections.Generic;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;

namespace RPGFramework.Core.Tests.Items
{
    /// <summary>An effect that allows or refuses being used, changes the members in the records it is given, answers one result, and records each use.</summary>
    internal sealed class FakeItemEffect : IItemEffect
    {
        private readonly bool         m_CanUse;
        private readonly int[]        m_Changes;
        private readonly EffectResult m_Result;
        private readonly List<int>    m_Used;

        internal FakeItemEffect(bool canUse, int[] changes, byte outcome) : this(canUse, changes, EffectResult.FromOutcome(outcome))
        {
        }

        internal FakeItemEffect(bool canUse, int[] changes, EffectResult result)
        {
            m_CanUse  = canUse;
            m_Changes = changes;
            m_Result  = result;
            m_Used    = new List<int>();
        }

        /// <summary>The record of each use, in order; -1 for a use on no one.</summary>
        internal IReadOnlyList<int> Used => m_Used;

        bool IItemEffect.CanUse(ItemDefinition item) => m_CanUse;

        bool IItemEffect.Changes(ItemDefinition item, int record) => Array.IndexOf(m_Changes, record) >= 0;

        EffectResult IItemEffect.Use(ItemDefinition item, int record)
        {
            m_Used.Add(record);

            return m_Result;
        }
    }
}
