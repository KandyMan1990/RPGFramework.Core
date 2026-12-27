namespace RPGFramework.Core.Items
{
    /// <summary>
    /// What came of an effect, an item's or a spell's: nothing more to say, <c>default</c>, as most have; the numbers it
    /// really did, where they may not be the ones it was given, as a rise cut short by a limit; or the outcome its module
    /// leaves with, as starting a battle from the menu does.
    /// </summary>
    public readonly struct EffectResult
    {
        private readonly byte  m_Outcome;
        private readonly long? m_FirstAmount;
        private readonly long? m_SecondAmount;

        /// <summary>The number the entry's Used Text shows for <c>{Amount}</c>, in place of its first argument.</summary>
        public EffectResult(long firstAmount) : this(0, firstAmount, null)
        {
        }

        /// <summary>The numbers the entry's Used Text shows for <c>{Amount}</c> and <c>{Amount 2}</c>, in place of its two arguments.</summary>
        public EffectResult(long firstAmount, long secondAmount) : this(0, firstAmount, secondAmount)
        {
        }

        private EffectResult(byte outcome, long? firstAmount, long? secondAmount)
        {
            m_Outcome      = outcome;
            m_FirstAmount  = firstAmount;
            m_SecondAmount = secondAmount;
        }

        /// <summary>The outcome the module using the entry reports as it leaves; 0 to stay.</summary>
        internal byte Outcome => m_Outcome;

        /// <summary>The first number, null for the entry's own.</summary>
        internal long? FirstAmount => m_FirstAmount;

        /// <summary>The second number, null for the entry's own.</summary>
        internal long? SecondAmount => m_SecondAmount;

        /// <summary>The effect ends its module, which leaves with this outcome.</summary>
        public static EffectResult FromOutcome(byte outcome) => new EffectResult(outcome, null, null);
    }
}
