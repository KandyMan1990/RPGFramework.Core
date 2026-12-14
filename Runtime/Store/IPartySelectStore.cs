using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;

namespace RPGFramework.Core.Store
{
    /// <summary>
    /// Whether the player can change the party from the party menu right now, and whether they may leave it short. Both
    /// defaults in the variable map are the game's policy, so where the party is changed is a choice a game makes.
    /// </summary>
    public interface IPartySelectStore
    {
        /// <summary>Whether the party menu offers party select now.</summary>
        bool IsPartySelectEnabled { get; }

        /// <summary>Whether party select may be left with a slot empty that a member out of the party could fill.</summary>
        bool PartyMayBeShort { get; }

        /// <summary>Allows or forbids party select until it is set again or a module resets it.</summary>
        void SetPartySelectEnabled(bool enabled);

        /// <summary>Back to the game's policy, as a module does on entering a place.</summary>
        void ResetPartySelectEnabled();
    }

    /// <summary>
    /// Kept in <see cref="CoreVariables.PARTY_SELECT_ENABLED" /> and <see cref="CoreVariables.PARTY_MAY_BE_SHORT" />, in
    /// Session memory, so neither is ever saved and every new game and load writes the current build's defaults.
    /// </summary>
    internal sealed class PartySelectStore : IPartySelectStore
    {
        private readonly IMemoryService m_MemoryService;
        private readonly ushort         m_EnabledAddress;
        private readonly bool           m_EnabledDefault;
        private readonly ushort         m_MayBeShortAddress;

        public PartySelectStore(IMemoryService memoryService, IVariableMap variableMap)
        {
            variableMap.TryGetVariable(CoreVariables.PARTY_SELECT_ENABLED, out VariableDefinition enabled);
            variableMap.TryGetVariable(CoreVariables.PARTY_MAY_BE_SHORT,   out VariableDefinition mayBeShort);

            m_MemoryService     = memoryService;
            m_EnabledAddress    = (ushort)enabled.Offset;
            m_EnabledDefault    = VariableDefaults.ToBool(enabled.DefaultValue);
            m_MayBeShortAddress = (ushort)mayBeShort.Offset;
        }

        bool IPartySelectStore.IsPartySelectEnabled => m_MemoryService.ReadBool(MemoryBank.Session, m_EnabledAddress);

        bool IPartySelectStore.PartyMayBeShort => m_MemoryService.ReadBool(MemoryBank.Session, m_MayBeShortAddress);

        void IPartySelectStore.SetPartySelectEnabled(bool enabled) => m_MemoryService.WriteBool(MemoryBank.Session, m_EnabledAddress, enabled);

        void IPartySelectStore.ResetPartySelectEnabled() => m_MemoryService.WriteBool(MemoryBank.Session, m_EnabledAddress, m_EnabledDefault);
    }
}
