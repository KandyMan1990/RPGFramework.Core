using System;
using System.Collections.Generic;

namespace RPGFramework.Core.Levels
{
    /// <summary>What came of giving a member points: how many levels they gained, and what there is to say of it.</summary>
    public readonly struct Growth
    {
        private readonly ulong[] m_Texts;

        /// <param name="levels">How many levels were gained; 0 for none.</param>
        /// <param name="texts">The hashes of the localisation keys of what to tell the player, in order; null for nothing.</param>
        public Growth(int levels, ulong[] texts)
        {
            Levels  = levels;
            m_Texts = texts;
        }

        /// <summary>How many levels were gained; 0 for none.</summary>
        public int Levels { get; }

        /// <summary>The hashes of the localisation keys of what to tell the player, in order: a spell learnt.</summary>
        public IReadOnlyList<ulong> Texts => m_Texts ?? Array.Empty<ulong>();
    }
}
