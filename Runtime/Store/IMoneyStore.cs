using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using Unity.Mathematics;

namespace RPGFramework.Core.Store
{
    /// <summary>
    /// The party's money, and what changes it, so the game's maximum is held in one place. A script or a layout reads
    /// <see cref="CoreVariables.MONEY" />.
    /// </summary>
    public interface IMoneyStore
    {
        /// <summary>What the party has.</summary>
        uint Money { get; }

        /// <summary>
        /// Changes the party's money by an amount, negative to take some away, holding it between none and the game's
        /// maximum.
        /// </summary>
        void AddMoney(long amount);
    }

    /// <summary>
    /// Kept in <see cref="CoreVariables.MONEY" />, so a save holds it and a new game starts from its default, and limited
    /// by the default of <see cref="CoreVariables.MONEY_MAXIMUM" />.
    /// </summary>
    internal sealed class MoneyStore : IMoneyStore
    {
        private readonly IMemoryService m_MemoryService;
        private readonly ushort         m_MoneyAddress;
        private readonly ushort         m_MaximumAddress;

        public MoneyStore(IMemoryService memoryService, IVariableMap variableMap)
        {
            variableMap.TryGetVariable(CoreVariables.MONEY,         out VariableDefinition money);
            variableMap.TryGetVariable(CoreVariables.MONEY_MAXIMUM, out VariableDefinition maximum);

            m_MemoryService  = memoryService;
            m_MoneyAddress   = (ushort)money.Offset;
            m_MaximumAddress = (ushort)maximum.Offset;
        }

        uint IMoneyStore.Money => Money;

        void IMoneyStore.AddMoney(long amount)
        {
            uint maximum = m_MemoryService.ReadUint(MemoryBank.Session, m_MaximumAddress);
            long money   = Money;
            long limit   = maximum == 0 ? uint.MaxValue : maximum;

            // The amount is held to what there is room for, not the sum, which could pass a long.
            long change = math.clamp(amount, -money, limit - money);

            m_MemoryService.WriteUint(MemoryBank.Persistent, m_MoneyAddress, (uint)(money + change));
        }

        private uint Money => m_MemoryService.ReadUint(MemoryBank.Persistent, m_MoneyAddress);
    }
}
