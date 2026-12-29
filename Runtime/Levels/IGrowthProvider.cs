using System;

namespace RPGFramework.Core.Levels
{
    /// <summary>
    /// What growing means to the game: what a level raises, and points that are not experience. A game implements it and
    /// binds it in its global installer; Core binds one that raises nothing, so a game without levels binds nothing.
    /// </summary>
    public interface IGrowthProvider
    {
        /// <summary>The sheets of the texts it returns, by their names' hashes, which whatever shows them loads first.</summary>
        ulong[] Sheets { get; }

        /// <summary>
        /// Raises whatever the member in this roster record gains by reaching a level: their numbers, a spell, a random
        /// gain, written to the game's own fields. Called once for each level gained, in order, and never again for one, so
        /// a gain rolled here holds. Returns the hashes of the localisation keys of what to tell the player, or null for
        /// nothing.
        /// </summary>
        ulong[] OnLevelGained(int record, int level);

        /// <summary>
        /// Gives points other than experience, by their name's hash: to a member, or to the party as a whole where the
        /// record is -1. Returns what came of them, a level of the game's own among it.
        /// </summary>
        Growth AddPoints(int record, ulong points, uint amount);

        /// <summary>How many more of these points the member needs for whatever comes next; 0 where nothing does.</summary>
        uint GetToNext(int record, ulong points);
    }

    /// <summary>The growth of a game that raises nothing: Core binds it unless the game's installer binds its own.</summary>
    internal sealed class NullGrowthProvider : IGrowthProvider
    {
        ulong[] IGrowthProvider.Sheets => Array.Empty<ulong>();

        ulong[] IGrowthProvider.OnLevelGained(int record, int level) => null;

        Growth IGrowthProvider.AddPoints(int record, ulong points, uint amount) => default;

        uint IGrowthProvider.GetToNext(int record, ulong points) => 0;
    }
}
