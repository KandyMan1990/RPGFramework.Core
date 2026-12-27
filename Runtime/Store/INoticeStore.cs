using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;

namespace RPGFramework.Core.Store
{
    /// <summary>How a line over the screen is shown, one that waits for no one: the game's own, read as each goes up.</summary>
    public interface INoticeStore
    {
        /// <summary>The seconds a line stays; above zero.</summary>
        float Seconds { get; }
    }

    /// <summary>
    /// Kept in <see cref="CoreVariables.NOTICE_SECONDS" />, a Session variable whose default every new game and load writes.
    /// </summary>
    internal sealed class NoticeStore : INoticeStore
    {
        private readonly IMemoryService m_MemoryService;
        private readonly ushort         m_SecondsAddress;

        public NoticeStore(IMemoryService memoryService, IVariableMap variableMap)
        {
            variableMap.TryGetVariable(CoreVariables.NOTICE_SECONDS, out VariableDefinition seconds);

            m_MemoryService  = memoryService;
            m_SecondsAddress = (ushort)seconds.Offset;
        }

        float INoticeStore.Seconds => m_MemoryService.ReadFloat(MemoryBank.Session, m_SecondsAddress);
    }
}
