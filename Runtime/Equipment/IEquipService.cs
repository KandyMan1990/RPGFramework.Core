using RPGFramework.Core.Databases;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.Store;
using Unity.Mathematics;

namespace RPGFramework.Core.Equipment
{
    /// <summary>
    /// The rules of changing what a member wears, whatever changes it: a piece comes out of the equipment inventory as it
    /// goes on, and what comes off goes back, refused where it would not fit. Who may wear a piece is the equipment
    /// database's and then the game's <see cref="IEquipmentProvider" />'s, which refreshes the member after each change.
    /// A method that asks who may wear what takes the database its caller loaded; a script's three, <see cref="CountWorn" />,
    /// <see cref="TakeAway" /> and <see cref="TakeOffEverything" />, ask nothing of it. Core binds it.
    /// </summary>
    public interface IEquipService
    {
        /// <summary>
        /// Whether the member in this roster record could wear this piece, one the database has, in this slot, carried or
        /// not, as a shop shows of one it sells: the slot takes its kind, its entry lets the member's character wear it,
        /// and the provider allows it.
        /// </summary>
        bool CanWear(IEquipmentDatabase equipment, int record, int slot, ulong piece);

        /// <summary>
        /// Whether the member in this roster record can put on this piece in this slot now: they can wear it, as
        /// <see cref="CanWear" /> says, the equipment inventory holds one, and what comes off has room to go back.
        /// </summary>
        bool CanEquip(IEquipmentDatabase equipment, int record, int slot, ulong piece);

        /// <summary>
        /// Puts the piece on, one taken from the equipment inventory and what came off put back, and refreshes the member;
        /// whether it did, as it does only what <see cref="CanEquip" /> allows.
        /// </summary>
        bool Equip(IEquipmentDatabase equipment, int record, int slot, ulong piece);

        /// <summary>Whether the slot may be left empty, holds something, and what it holds has room to go back.</summary>
        bool CanRemove(IEquipmentDatabase equipment, int record, int slot);

        /// <summary>Takes off what the slot holds, back to the equipment inventory, and refreshes the member; whether it did.</summary>
        bool Remove(IEquipmentDatabase equipment, int record, int slot);

        /// <summary>Whether any of the member's slots can be emptied now, as <see cref="CanRemove" /> says.</summary>
        bool CanRemoveAll(IEquipmentDatabase equipment, int record);

        /// <summary>
        /// Takes off what every slot that may be empty holds, in order, each while it has room to go back, and refreshes the
        /// member once; whether anything came off.
        /// </summary>
        bool RemoveAll(IEquipmentDatabase equipment, int record);

        /// <summary>
        /// Takes off everything the member wears, a slot that must hold something emptied too, as a script does of someone
        /// leaving, each piece back to the equipment inventory while it has room and left on where it has none; the member
        /// refreshed once.
        /// </summary>
        void TakeOffEverything(int record);

        /// <summary>How many of a piece are worn by everyone who has joined, in the party or not.</summary>
        int CountWorn(ulong piece);

        /// <summary>
        /// Takes some of a piece from the party for good: those in the equipment inventory first, then those worn by
        /// everyone who has joined, in the roster's order, a slot that must hold something emptied too; each member it was
        /// taken off refreshed. Nothing more once there are none.
        /// </summary>
        void TakeAway(ulong piece, int count);

        /// <summary>
        /// The playthrough as it would be with this piece in the member's slot, 0 for the slot emptied, read as a save's
        /// preview is: the slot written and the member refreshed, then everything put back as it was. Nothing is checked,
        /// and the equipment inventory is not touched.
        /// </summary>
        SavePreview Preview(int record, int slot, ulong piece);
    }

    internal sealed class EquipService : IEquipService
    {
        private readonly IEquipmentStore          m_Equipment;
        private readonly IEquipmentInventoryStore m_Inventory;
        private readonly IPartyStore              m_Party;
        private readonly IEquipmentProvider       m_Provider;
        private readonly ISaveDataService         m_Saves;
        private readonly EquipmentTrial           m_Trial;

        internal EquipService(IEquipmentStore          equipment,
                              IEquipmentInventoryStore inventory,
                              IPartyStore              party,
                              IEquipmentProvider       provider,
                              ISaveDataService         saves,
                              IMemoryBankAccess        banks)
        {
            m_Equipment = equipment;
            m_Inventory = inventory;
            m_Party     = party;
            m_Provider  = provider;
            m_Saves     = saves;
            m_Trial     = new EquipmentTrial(banks, equipment, provider);
        }

        bool IEquipService.CanWear(IEquipmentDatabase equipment, int record, int slot, ulong piece) => CanWear(equipment, record, slot, piece);

        bool IEquipService.CanEquip(IEquipmentDatabase equipment, int record, int slot, ulong piece) => CanEquip(equipment, record, slot, piece);

        bool IEquipService.Equip(IEquipmentDatabase equipment, int record, int slot, ulong piece)
        {
            if (!CanEquip(equipment, record, slot, piece))
            {
                return false;
            }

            ulong worn = m_Equipment.GetEquipped(record, slot);

            m_Inventory.AddItem(piece, -1);

            if (worn != 0)
            {
                m_Inventory.AddItem(worn, 1);
            }

            m_Equipment.SetEquipped(record, slot, piece);
            m_Provider.Refresh(record);

            return true;
        }

        bool IEquipService.CanRemove(IEquipmentDatabase equipment, int record, int slot) => CanRemove(equipment, record, slot);

        bool IEquipService.Remove(IEquipmentDatabase equipment, int record, int slot)
        {
            if (!CanRemove(equipment, record, slot))
            {
                return false;
            }

            TakeOff(record, slot);
            m_Provider.Refresh(record);

            return true;
        }

        bool IEquipService.CanRemoveAll(IEquipmentDatabase equipment, int record)
        {
            int slots = equipment.Slots.Count;

            for (int slot = 0; slot < slots; slot++)
            {
                if (CanRemove(equipment, record, slot))
                {
                    return true;
                }
            }

            return false;
        }

        bool IEquipService.RemoveAll(IEquipmentDatabase equipment, int record)
        {
            int  slots   = equipment.Slots.Count;
            bool removed = false;

            for (int slot = 0; slot < slots; slot++)
            {
                if (CanRemove(equipment, record, slot))
                {
                    TakeOff(record, slot);
                    removed = true;
                }
            }

            if (removed)
            {
                m_Provider.Refresh(record);
            }

            return removed;
        }

        void IEquipService.TakeOffEverything(int record)
        {
            bool removed = false;

            for (int slot = 0; slot < m_Equipment.SlotCount; slot++)
            {
                ulong worn = m_Equipment.GetEquipped(record, slot);

                if (worn != 0 && m_Inventory.GetRoom(worn) > 0)
                {
                    TakeOff(record, slot);
                    removed = true;
                }
            }

            if (removed)
            {
                m_Provider.Refresh(record);
            }
        }

        int IEquipService.CountWorn(ulong piece)
        {
            int count = 0;

            for (int record = 0; record < m_Party.RosterSize; record++)
            {
                if (!m_Party.HasJoined(record))
                {
                    continue;
                }

                for (int slot = 0; slot < m_Equipment.SlotCount; slot++)
                {
                    if (m_Equipment.GetEquipped(record, slot) == piece)
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        void IEquipService.TakeAway(ulong piece, int count)
        {
            int carried = math.min(count, m_Inventory.GetItemCount(piece));
            int left    = count - carried;

            m_Inventory.AddItem(piece, -carried);

            for (int record = 0; record < m_Party.RosterSize && left > 0; record++)
            {
                if (m_Party.HasJoined(record))
                {
                    left -= TakeFrom(record, piece, left);
                }
            }
        }

        SavePreview IEquipService.Preview(int record, int slot, ulong piece)
        {
            m_Trial.Begin(record, slot, piece);

            SavePreview preview = m_Saves.PreviewPlaythrough();

            m_Trial.End();

            return preview;
        }

        private bool CanWear(IEquipmentDatabase equipment, int record, int slot, ulong piece)
        {
            equipment.TryGetDefinition(piece, out EquipmentDefinition definition);

            return equipment.Slots[slot].Takes(definition.Kind)
                   && definition.CanBeWornBy(m_Party.GetCharacter(record))
                   && m_Provider.CanEquip(record, slot, piece);
        }

        private bool CanEquip(IEquipmentDatabase equipment, int record, int slot, ulong piece)
        {
            return CanWear(equipment, record, slot, piece)
                   && m_Inventory.GetItemCount(piece) > 0
                   && HasRoomFor(m_Equipment.GetEquipped(record, slot), piece);
        }

        private bool CanRemove(IEquipmentDatabase equipment, int record, int slot)
        {
            ulong worn = m_Equipment.GetEquipped(record, slot);

            return equipment.Slots[slot].CanBeEmpty && worn != 0 && m_Inventory.GetRoom(worn) > 0;
        }

        // What comes off goes onto its own slot, else into an empty one, which the piece going on leaves when it is the last.
        private bool HasRoomFor(ulong worn, ulong piece)
        {
            if (worn == 0 || worn == piece || m_Inventory.GetRoom(worn) > 0)
            {
                return true;
            }

            return m_Inventory.GetItemCount(worn) == 0 && m_Inventory.GetItemCount(piece) == 1;
        }

        private int TakeFrom(int record, ulong piece, int count)
        {
            int taken = 0;

            for (int slot = 0; slot < m_Equipment.SlotCount && taken < count; slot++)
            {
                if (m_Equipment.GetEquipped(record, slot) == piece)
                {
                    m_Equipment.SetEquipped(record, slot, 0);
                    taken++;
                }
            }

            if (taken > 0)
            {
                m_Provider.Refresh(record);
            }

            return taken;
        }

        private void TakeOff(int record, int slot)
        {
            m_Inventory.AddItem(m_Equipment.GetEquipped(record, slot), 1);
            m_Equipment.SetEquipped(record, slot, 0);
        }
    }
}
