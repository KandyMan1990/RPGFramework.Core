using RPGFramework.Core.Databases;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Equipment
{
    /// <summary>
    /// Equips a member with what the game thinks best. Core binds one keeping, slot by slot, what the game's
    /// <see cref="IEquipmentProvider" /> rates highest; a game binds its own for another measure of best, equipping through
    /// <see cref="IEquipService" /> so the equipment inventory's rules hold.
    /// </summary>
    public interface IEquipmentOptimiser
    {
        /// <summary>Equips the member in this roster record with what the game thinks best; whether anything changed.</summary>
        bool Optimise(IEquipmentDatabase equipment, int record);
    }

    /// <summary>
    /// Slot by slot, in order: what is worn, each piece in the equipment inventory the member can put on there, and
    /// nothing where the slot may be emptied, each tried and rated; the highest is kept, a tie keeping what is worn.
    /// </summary>
    internal sealed class EquipmentOptimiser : IEquipmentOptimiser
    {
        private readonly IEquipService            m_Equip;
        private readonly IEquipmentStore          m_Equipment;
        private readonly IEquipmentInventoryStore m_Inventory;
        private readonly IEquipmentProvider       m_Provider;
        private readonly EquipmentTrial           m_Trial;

        internal EquipmentOptimiser(IEquipService            equip,
                                    IEquipmentStore          equipment,
                                    IEquipmentInventoryStore inventory,
                                    IEquipmentProvider       provider,
                                    IMemoryBankAccess        banks)
        {
            m_Equip     = equip;
            m_Equipment = equipment;
            m_Inventory = inventory;
            m_Provider  = provider;
            m_Trial     = new EquipmentTrial(banks, equipment, provider);
        }

        bool IEquipmentOptimiser.Optimise(IEquipmentDatabase equipment, int record)
        {
            int  slots   = equipment.Slots.Count;
            bool changed = false;

            for (int slot = 0; slot < slots; slot++)
            {
                if (OptimiseSlot(equipment, record, slot))
                {
                    changed = true;
                }
            }

            return changed;
        }

        private bool OptimiseSlot(IEquipmentDatabase equipment, int record, int slot)
        {
            ulong worn     = m_Equipment.GetEquipped(record, slot);
            ulong best     = worn;
            long  bestRate = RateWith(record, slot, worn);

            for (int i = 0; i < m_Inventory.SlotCount; i++)
            {
                ulong piece = m_Inventory.GetSlotItem(i);

                if (piece == 0 || piece == worn || !m_Equip.CanEquip(equipment, record, slot, piece))
                {
                    continue;
                }

                long rate = RateWith(record, slot, piece);

                if (rate > bestRate)
                {
                    best     = piece;
                    bestRate = rate;
                }
            }

            if (worn != 0 && m_Equip.CanRemove(equipment, record, slot) && RateWith(record, slot, 0) > bestRate)
            {
                best = 0;
            }

            if (best == worn)
            {
                return false;
            }

            return best == 0 ? m_Equip.Remove(equipment, record, slot) : m_Equip.Equip(equipment, record, slot, best);
        }

        private long RateWith(int record, int slot, ulong piece)
        {
            m_Trial.Begin(record, slot, piece);

            long rate = m_Provider.Rate(record);

            m_Trial.End();

            return rate;
        }
    }
}
