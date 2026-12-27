namespace RPGFramework.Core.Spells
{
    /// <summary>
    /// What came of casting a spell: whether it was cast, so the caster paid for it, the numbers its text shows, and the
    /// outcome its effect answered.
    /// </summary>
    public readonly struct SpellCastResult
    {
        private readonly bool m_Cast;
        private readonly byte m_Outcome;
        private readonly long m_FirstAmount;
        private readonly long m_SecondAmount;

        internal SpellCastResult(bool cast, byte outcome, long firstAmount, long secondAmount)
        {
            m_Cast         = cast;
            m_Outcome      = outcome;
            m_FirstAmount  = firstAmount;
            m_SecondAmount = secondAmount;
        }

        /// <summary>Whether the spell changed anything, and so the caster paid for it.</summary>
        public bool Cast => m_Cast;

        /// <summary>The outcome the module casting the spell reports as it leaves; 0 to stay.</summary>
        public byte Outcome => m_Outcome;

        /// <summary>What <c>{Amount}</c> shows in the spell's text: what its effect says it did, or the spell's own first argument.</summary>
        public long FirstAmount => m_FirstAmount;

        /// <summary>What <c>{Amount 2}</c> shows in the spell's text: what its effect says it did, or the spell's own second argument.</summary>
        public long SecondAmount => m_SecondAmount;
    }
}
