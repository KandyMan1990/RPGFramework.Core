using RPGFramework.Core.Databases;

namespace RPGFramework.Core.Items
{
    /// <summary>
    /// What using an item does: the game's code for one of the effects its item database declares, held by the hash of
    /// the effect's name in its <see cref="IItemEffectDatabase" />. An item's two arguments tell the effect how much, or
    /// what (<see cref="ItemDefinition.FirstArgument" />), so one effect serves every item that does the same thing.
    /// </summary>
    public interface IItemEffect
    {
        /// <summary>Whether the item can be used now, beyond where its database allows it: a camp only where saving is allowed.</summary>
        bool CanUse(ItemDefinition item);

        /// <summary>Whether using the item on the member in this roster record would change anything.</summary>
        bool Changes(ItemDefinition item, int record);

        /// <summary>
        /// Uses the item on the member in this roster record, or on no one, -1, for an item whose target is
        /// <see cref="ItemTarget.None" />. Returns what came of it: <c>default</c> where the item's own arguments say it all.
        /// </summary>
        EffectResult Use(ItemDefinition item, int record);
    }
}
