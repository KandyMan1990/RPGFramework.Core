namespace RPGFramework.Core.Shops
{
    /// <summary>What a shop asks the player as they buy one kind of goods.</summary>
    public enum GoodsPurchase
    {
        /// <summary>How many the party buys, as of items.</summary>
        HowMany,

        /// <summary>Which member it is for, choosing them buying one, as of a spell learned once.</summary>
        Member,

        /// <summary>Which member they are for, then how many, as of a spell each member holds a stock of.</summary>
        MemberThenHowMany
    }
}
