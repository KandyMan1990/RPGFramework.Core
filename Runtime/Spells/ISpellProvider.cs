namespace RPGFramework.Core.Spells
{
    /// <summary>
    /// What each member can cast, by place in their list: the game's, as a stock kept by slot, spells learned and paid for
    /// in MP, or a list worked out from what a member equips are all a list of places. A game implements it and binds it
    /// in its global installer; Core binds one with no places unless the game has, so a game without magic binds nothing.
    /// </summary>
    public interface ISpellProvider
    {
        /// <summary>How many places the list of the member in this roster record has.</summary>
        int GetPlaceCount(int record);

        /// <summary>The hash of the spell's name in this place, as the spell database names it; 0 for an empty place.</summary>
        ulong GetSpell(int record, int place);

        /// <summary>The number the place's row shows: what is left of a stock, or what a cast costs.</summary>
        int GetNumber(int record, int place);

        /// <summary>Whether the member can cast the spell in this place now: one left, enough to pay, not kept from casting.</summary>
        bool CanCast(int record, int place);

        /// <summary>Pays for a cast of the spell in this place: one from the stock, or its cost.</summary>
        void Spend(int record, int place);
    }

    /// <summary>The lists of a game without magic: Core binds it unless the game's installer binds its own.</summary>
    internal sealed class NullSpellProvider : ISpellProvider
    {
        int ISpellProvider.GetPlaceCount(int record) => 0;

        ulong ISpellProvider.GetSpell(int record, int place) => 0;

        int ISpellProvider.GetNumber(int record, int place) => 0;

        bool ISpellProvider.CanCast(int record, int place) => false;

        void ISpellProvider.Spend(int record, int place)
        {
        }
    }
}
