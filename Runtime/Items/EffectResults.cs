namespace RPGFramework.Core.Items
{
    /// <summary>
    /// What came of an effect used on several members, one after another: the first outcome any of them answered, and the
    /// first number any of them gave, or the entry's own argument where none did.
    /// </summary>
    internal struct EffectResults
    {
        private readonly long m_FirstArgument;
        private readonly long m_SecondArgument;

        private bool  m_Any;
        private byte  m_Outcome;
        private long? m_FirstAmount;
        private long? m_SecondAmount;

        internal EffectResults(long firstArgument, long secondArgument)
        {
            m_FirstArgument  = firstArgument;
            m_SecondArgument = secondArgument;
            m_Any            = false;
            m_Outcome        = 0;
            m_FirstAmount    = null;
            m_SecondAmount   = null;
        }

        /// <summary>Whether the effect was used at all.</summary>
        internal bool Any => m_Any;

        internal byte Outcome => m_Outcome;

        internal long FirstAmount => m_FirstAmount ?? m_FirstArgument;

        internal long SecondAmount => m_SecondAmount ?? m_SecondArgument;

        internal void Add(EffectResult result)
        {
            m_Any = true;

            if (m_Outcome == 0)
            {
                m_Outcome = result.Outcome;
            }

            m_FirstAmount  ??= result.FirstAmount;
            m_SecondAmount ??= result.SecondAmount;
        }
    }
}
