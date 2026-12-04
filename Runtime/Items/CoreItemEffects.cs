using System.Collections.Generic;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;

namespace RPGFramework.Core.Items
{
    /// <summary>
    /// The effects Core has code for, by their names' hashes, answered before the game's: an item database declares them
    /// as it declares any effect, and a game's own effect takes a name of its own.
    /// </summary>
    internal sealed class CoreItemEffects
    {
        internal const string HEAL   = "Heal";
        internal const string REVIVE = "Revive";
        internal const string CAMP   = "Camp";

        private readonly Dictionary<ulong, IItemEffect> m_Effects;

        internal CoreItemEffects(IHitPointStore hitPoints, ISaveEnabledStore saveEnabled)
        {
            m_Effects = new Dictionary<ulong, IItemEffect>
            {
                { Fnv1a64.Hash(HEAL), new HealEffect(hitPoints) },
                { Fnv1a64.Hash(REVIVE), new ReviveEffect(hitPoints) },
                { Fnv1a64.Hash(CAMP), new CampEffect(hitPoints, saveEnabled) }
            };
        }

        internal IReadOnlyDictionary<ulong, IItemEffect> Effects => m_Effects;
    }
}
