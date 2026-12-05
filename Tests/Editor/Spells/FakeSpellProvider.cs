using System.Collections.Generic;
using RPGFramework.Core.Spells;

namespace RPGFramework.Core.Tests.Spells
{
    /// <summary>A provider whose members can all cast, or none, and which records each payment.</summary>
    internal sealed class FakeSpellProvider : ISpellProvider
    {
        private readonly bool      m_CanCast;
        private readonly List<int> m_Payers;
        private readonly List<int> m_Places;

        internal FakeSpellProvider(bool canCast)
        {
            m_CanCast = canCast;
            m_Payers  = new List<int>();
            m_Places  = new List<int>();
        }

        /// <summary>The roster record of each member who paid, in order.</summary>
        internal IReadOnlyList<int> Payers => m_Payers;

        /// <summary>The place in their list each paid from, in order.</summary>
        internal IReadOnlyList<int> Places => m_Places;

        int ISpellProvider.GetPlaceCount(int record) => 0;

        ulong ISpellProvider.GetSpell(int record, int place) => 0;

        int ISpellProvider.GetNumber(int record, int place) => 0;

        bool ISpellProvider.CanCast(int record, int place) => m_CanCast;

        void ISpellProvider.Spend(int record, int place)
        {
            m_Payers.Add(record);
            m_Places.Add(place);
        }
    }
}
