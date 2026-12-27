namespace RPGFramework.Core.Items
{
    /// <summary>
    /// What came of using an item: whether it was used, so one was taken away, the numbers its text shows, and the outcome
    /// its effect answered.
    /// </summary>
    public readonly struct ItemUseResult
    {
        private readonly bool m_Used;
        private readonly byte m_Outcome;
        private readonly long m_FirstAmount;
        private readonly long m_SecondAmount;

        internal ItemUseResult(bool used, byte outcome, long firstAmount, long secondAmount)
        {
            m_Used         = used;
            m_Outcome      = outcome;
            m_FirstAmount  = firstAmount;
            m_SecondAmount = secondAmount;
        }

        /// <summary>Whether the item changed anything, and so one was taken away.</summary>
        public bool Used => m_Used;

        /// <summary>The outcome the module using the item reports as it leaves; 0 to stay.</summary>
        public byte Outcome => m_Outcome;

        /// <summary>What <c>{Amount}</c> shows in the item's text: what its effect says it did, or the item's own first argument.</summary>
        public long FirstAmount => m_FirstAmount;

        /// <summary>What <c>{Amount 2}</c> shows in the item's text: what its effect says it did, or the item's own second argument.</summary>
        public long SecondAmount => m_SecondAmount;
    }
}
