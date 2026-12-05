namespace RPGFramework.Core.Spells
{
    /// <summary>What came of casting a spell: whether it was cast, so the caster paid for it, and the outcome its effect answered.</summary>
    public readonly struct SpellCastResult
    {
        private readonly bool m_Cast;
        private readonly byte m_Outcome;

        internal SpellCastResult(bool cast, byte outcome)
        {
            m_Cast    = cast;
            m_Outcome = outcome;
        }

        /// <summary>Whether the spell changed anything, and so the caster paid for it.</summary>
        public bool Cast => m_Cast;

        /// <summary>The outcome the module casting the spell reports as it leaves; 0 to stay.</summary>
        public byte Outcome => m_Outcome;
    }
}
