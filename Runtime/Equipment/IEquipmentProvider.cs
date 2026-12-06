namespace RPGFramework.Core.Equipment
{
    /// <summary>
    /// What a member's equipment means to the game: who may wear a piece beyond what the equipment database allows, and
    /// what wearing it gives. A game implements it and binds it in its global installer; Core binds one that allows what
    /// the data does and gives nothing, so a game without equipment binds nothing.
    /// </summary>
    public interface IEquipmentProvider
    {
        /// <summary>
        /// Whether the member in this roster record can wear the piece in this slot, beyond the kinds the slot takes and
        /// who the piece's entry says may wear it: a level they must reach, what else they wear, a slot not yet open.
        /// Asked only once those have allowed it, so it narrows what the data allows and never widens it.
        /// </summary>
        bool CanEquip(int record, int slot, ulong piece);

        /// <summary>
        /// Brings up to date whatever the member's equipment decides, from what they wear now: their numbers, written to
        /// the game's own fields, and anything else the game keeps from it. Also run on a change being tried, which is put
        /// back, so it writes only variables.
        /// </summary>
        void Refresh(int record);

        /// <summary>How strong the member is with what they wear now, by the game's own measure, for Core's optimiser.</summary>
        long Rate(int record);
    }

    /// <summary>The equipment of a game that gives it no meaning: Core binds it unless the game's installer binds its own.</summary>
    internal sealed class NullEquipmentProvider : IEquipmentProvider
    {
        bool IEquipmentProvider.CanEquip(int record, int slot, ulong piece) => true;

        void IEquipmentProvider.Refresh(int record)
        {
        }

        long IEquipmentProvider.Rate(int record) => 0;
    }
}
