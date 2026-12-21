using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;

namespace RPGFramework.Core.Store
{
    /// <summary>How a paused module's window looks: the game's own, so a module reads it as it shows the window.</summary>
    public interface IPauseStore
    {
        /// <summary>The seconds the window's word stays lit, and then out, as it blinks; above zero.</summary>
        float BlinkSeconds { get; }
    }

    /// <summary>
    /// Kept in <see cref="CoreVariables.PAUSE_BLINK_SECONDS" />, a Session variable whose default every new game and load
    /// writes.
    /// </summary>
    internal sealed class PauseStore : IPauseStore
    {
        private readonly IMemoryService m_MemoryService;
        private readonly ushort         m_BlinkSecondsAddress;

        public PauseStore(IMemoryService memoryService, IVariableMap variableMap)
        {
            variableMap.TryGetVariable(CoreVariables.PAUSE_BLINK_SECONDS, out VariableDefinition blinkSeconds);

            m_MemoryService       = memoryService;
            m_BlinkSecondsAddress = (ushort)blinkSeconds.Offset;
        }

        float IPauseStore.BlinkSeconds => m_MemoryService.ReadFloat(MemoryBank.Session, m_BlinkSecondsAddress);
    }
}
