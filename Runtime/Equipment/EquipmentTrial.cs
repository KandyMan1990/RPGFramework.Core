using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Equipment
{
    /// <summary>
    /// A piece tried in a member's slot and put back: the Persistent and Session banks copied, the slot written and the
    /// member refreshed by the game's provider, then both banks restored byte for byte. Nothing else runs between, so
    /// nothing sees the trial but its caller.
    /// </summary>
    internal sealed class EquipmentTrial
    {
        private readonly IMemoryBankAccess  m_Banks;
        private readonly IEquipmentStore    m_Equipment;
        private readonly IEquipmentProvider m_Provider;

        private byte[] m_Persistent;
        private byte[] m_Session;

        internal EquipmentTrial(IMemoryBankAccess banks, IEquipmentStore equipment, IEquipmentProvider provider)
        {
            m_Banks      = banks;
            m_Equipment  = equipment;
            m_Provider   = provider;
            m_Persistent = null;
            m_Session    = null;
        }

        internal void Begin(int record, int slot, ulong piece)
        {
            m_Persistent = m_Banks.Copy(MemoryBank.Persistent);
            m_Session    = m_Banks.Copy(MemoryBank.Session);

            m_Equipment.SetEquipped(record, slot, piece);
            m_Provider.Refresh(record);
        }

        internal void End()
        {
            m_Banks.Restore(MemoryBank.Persistent, m_Persistent);
            m_Banks.Restore(MemoryBank.Session, m_Session);

            m_Persistent = null;
            m_Session    = null;
        }
    }
}
