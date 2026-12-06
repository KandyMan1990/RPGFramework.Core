using System.Collections.Generic;
using RPGFramework.Core.Equipment;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Equipment
{
    /// <summary>
    /// A game's equipment as a table of what each piece gives: refreshing writes the sum of what a member wears to their
    /// <c>Power</c>, and a mark to the Session bank, and the rate is that Power. It allows every piece but one a test refuses.
    /// </summary>
    internal sealed class FakeEquipmentProvider : IEquipmentProvider
    {
        private const ushort REFRESHED = 4;

        private readonly IMemoryService  m_Memory;
        private readonly IEquipmentStore m_Equipment;
        private readonly ulong[]         m_Pieces;
        private readonly int[]           m_Powers;
        private readonly List<int>       m_Refreshed;

        private ulong m_Refused;

        internal FakeEquipmentProvider(IMemoryService memory, IEquipmentStore equipment)
        {
            m_Memory    = memory;
            m_Equipment = equipment;
            m_Pieces    = new[] { EquipmentGame.BRONZE, EquipmentGame.IRON, EquipmentGame.COPPER, EquipmentGame.STAFF, EquipmentGame.LEATHER, EquipmentGame.CHAIN };
            m_Powers    = new[] { 4, 9, 1, 20, 3, 7 };
            m_Refreshed = new List<int>();
            m_Refused   = 0;
        }

        /// <summary>Each roster record refreshed, in order.</summary>
        internal IReadOnlyList<int> Refreshed => m_Refreshed;

        internal static int ReadPower(IMemoryService memory, int record) => memory.ReadUshort(MemoryBank.Persistent, EquipmentGame.PowerAt(record));

        internal void Refuse(ulong piece)
        {
            m_Refused = piece;
        }

        internal void SetPower(ulong piece, int power)
        {
            for (int i = 0; i < m_Pieces.Length; i++)
            {
                if (m_Pieces[i] == piece)
                {
                    m_Powers[i] = power;
                }
            }
        }

        internal void ClearCalls()
        {
            m_Refreshed.Clear();
        }

        bool IEquipmentProvider.CanEquip(int record, int slot, ulong piece) => piece != m_Refused;

        void IEquipmentProvider.Refresh(int record)
        {
            int power = 0;

            for (int slot = 0; slot < m_Equipment.SlotCount; slot++)
            {
                power += PowerOf(m_Equipment.GetEquipped(record, slot));
            }

            m_Memory.WriteUshort(MemoryBank.Persistent, EquipmentGame.PowerAt(record), (ushort)power);
            m_Memory.WriteByte(MemoryBank.Session, REFRESHED, (byte)(record + 1));
            m_Refreshed.Add(record);
        }

        long IEquipmentProvider.Rate(int record) => ReadPower(m_Memory, record);

        private int PowerOf(ulong piece)
        {
            for (int i = 0; i < m_Pieces.Length; i++)
            {
                if (m_Pieces[i] == piece)
                {
                    return m_Powers[i];
                }
            }

            return 0;
        }
    }
}
