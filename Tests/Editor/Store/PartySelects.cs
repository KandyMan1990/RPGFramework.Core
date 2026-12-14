using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>Party select's store over a map holding the game's two policies, each new game's defaults written.</summary>
    internal static class PartySelects
    {
        internal static IPartySelectStore Make(bool enabledByDefault, bool mayBeShort)
        {
            TestVariableMap map = new TestVariableMap().Add(CoreVariables.PARTY_SELECT_ENABLED, MemoryBank.Session, VariableWidth.Bool, 0, enabledByDefault ? 1UL : 0UL)
                                                       .Add(CoreVariables.PARTY_MAY_BE_SHORT,   MemoryBank.Session, VariableWidth.Bool, 1, mayBeShort ? 1UL : 0UL);

            MemoryService memory = TestMemory.Make(16);

            VariableDefaults.Write(memory, map, MemoryBank.Session);

            return new PartySelectStore(memory, map);
        }
    }
}
