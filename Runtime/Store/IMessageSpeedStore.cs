using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using Unity.Mathematics;

namespace RPGFramework.Core.Store
{
    /// <summary>
    /// How fast a message types: the game's range of message speeds, from which the player's setting picks, and whether
    /// a press may finish the typing early.
    /// </summary>
    internal interface IMessageSpeedStore
    {
        /// <summary>
        /// Whether a press finishes a message's typing early, up to its next wait, where nothing has said otherwise: the
        /// game's policy.
        /// </summary>
        bool PressFinishesTyping { get; }

        /// <summary>
        /// The characters a second text types at for a message speed setting: 0 the game's slowest, 1 its fastest, and
        /// in a straight line between them.
        /// </summary>
        float GetCharactersPerSecond(float messageSpeed);
    }

    /// <summary>
    /// Kept in <see cref="CoreVariables.MESSAGE_SPEED_SLOWEST" />, <see cref="CoreVariables.MESSAGE_SPEED_FASTEST" /> and
    /// <see cref="CoreVariables.PRESS_FINISHES_TYPING" />, Session variables whose defaults every new game and load
    /// writes, so the current build's are used whatever the player's settings file holds.
    /// </summary>
    internal sealed class MessageSpeedStore : IMessageSpeedStore
    {
        private readonly IMemoryService m_MemoryService;
        private readonly ushort         m_SlowestAddress;
        private readonly ushort         m_FastestAddress;
        private readonly ushort         m_PressFinishesTypingAddress;

        public MessageSpeedStore(IMemoryService memoryService, IVariableMap variableMap)
        {
            variableMap.TryGetVariable(CoreVariables.MESSAGE_SPEED_SLOWEST, out VariableDefinition slowest);
            variableMap.TryGetVariable(CoreVariables.MESSAGE_SPEED_FASTEST, out VariableDefinition fastest);
            variableMap.TryGetVariable(CoreVariables.PRESS_FINISHES_TYPING, out VariableDefinition pressFinishesTyping);

            m_MemoryService              = memoryService;
            m_SlowestAddress             = (ushort)slowest.Offset;
            m_FastestAddress             = (ushort)fastest.Offset;
            m_PressFinishesTypingAddress = (ushort)pressFinishesTyping.Offset;
        }

        bool IMessageSpeedStore.PressFinishesTyping => m_MemoryService.ReadBool(MemoryBank.Session, m_PressFinishesTypingAddress);

        float IMessageSpeedStore.GetCharactersPerSecond(float messageSpeed)
        {
            float slowest = m_MemoryService.ReadFloat(MemoryBank.Session, m_SlowestAddress);
            float fastest = m_MemoryService.ReadFloat(MemoryBank.Session, m_FastestAddress);

            return math.lerp(slowest, fastest, messageSpeed);
        }
    }
}
