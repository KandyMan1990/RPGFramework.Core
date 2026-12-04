namespace RPGFramework.Core.Items
{
    /// <summary>What came of using an item: whether it was used, so one was taken away, and the outcome its effect answered.</summary>
    public readonly struct ItemUseResult
    {
        private readonly bool m_Used;
        private readonly byte m_Outcome;

        internal ItemUseResult(bool used, byte outcome)
        {
            m_Used    = used;
            m_Outcome = outcome;
        }

        /// <summary>Whether the item changed anything, and so one was taken away.</summary>
        public bool Used => m_Used;

        /// <summary>The outcome the module using the item reports as it leaves; 0 to stay.</summary>
        public byte Outcome => m_Outcome;
    }
}
