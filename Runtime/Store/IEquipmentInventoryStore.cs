using RPGFramework.Core.Memory;

namespace RPGFramework.Core.Store
{
    /// <summary>
    /// The party's equipment not worn, as <see cref="CoreVariables.EQUIPMENT_INVENTORY" /> holds it: a slot each, a
    /// piece's name hash and how many, zero for an empty slot. A piece has one slot, which adding stacks onto, up to
    /// <see cref="CoreVariables.ITEM_COUNT_MAXIMUM" />. A slot's other fields are the game's.
    /// </summary>
    public interface IEquipmentInventoryStore
    {
        /// <summary>How many slots the equipment inventory has: the game's count.</summary>
        int SlotCount { get; }

        /// <summary>The piece a slot holds, as its name's hash; zero for an empty slot.</summary>
        ulong GetSlotItem(int slot);

        /// <summary>How many of its piece a slot holds.</summary>
        int GetSlotCount(int slot);

        /// <summary>How many of a piece the party has, not counting those worn.</summary>
        int GetItemCount(ulong piece);

        /// <summary>
        /// Adds some of a piece, or takes some away with a negative count, as <see cref="IInventoryStore.AddItem" /> does
        /// an item's.
        /// </summary>
        void AddItem(ulong piece, int count);

        /// <summary>
        /// How many more of a piece fit: the room on its own slot, else the most a slot holds while one is empty, else 0.
        /// </summary>
        int GetRoom(ulong piece);
    }

    /// <summary>
    /// Kept in <see cref="CoreVariables.EQUIPMENT_INVENTORY" />, so a save holds the party's equipment and a new game
    /// starts from the map's defaults.
    /// </summary>
    internal sealed class EquipmentInventoryStore : IEquipmentInventoryStore
    {
        private readonly InventorySlots m_Slots;

        public EquipmentInventoryStore(IMemoryService memoryService, IVariableMap variableMap)
        {
            m_Slots = new InventorySlots(memoryService, variableMap, CoreVariables.EQUIPMENT_INVENTORY);
        }

        int IEquipmentInventoryStore.SlotCount => m_Slots.SlotCount;

        ulong IEquipmentInventoryStore.GetSlotItem(int slot) => m_Slots.ItemIn(slot);

        int IEquipmentInventoryStore.GetSlotCount(int slot) => m_Slots.CountIn(slot);

        int IEquipmentInventoryStore.GetItemCount(ulong piece) => m_Slots.CountOf(piece);

        void IEquipmentInventoryStore.AddItem(ulong piece, int count)
        {
            m_Slots.Add(piece, count);
        }

        int IEquipmentInventoryStore.GetRoom(ulong piece) => m_Slots.RoomFor(piece);
    }
}
