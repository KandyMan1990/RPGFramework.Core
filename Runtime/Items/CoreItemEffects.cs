using System.Collections.Generic;
using RPGFramework.Core.Statuses;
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
        internal const string CURE   = "Cure";

        private readonly Dictionary<ulong, IItemEffect> m_Effects;

        internal CoreItemEffects(IHitPointStore hitPoints, IStatusStore statuses, StatusRules rules, ISaveEnabledStore saveEnabled)
        {
            m_Effects = new Dictionary<ulong, IItemEffect>
            {
                { Fnv1a64.Hash(HEAL), new HealEffect(hitPoints, rules) },
                { Fnv1a64.Hash(REVIVE), new ReviveEffect(hitPoints, statuses) },
                { Fnv1a64.Hash(CAMP), new CampEffect(hitPoints, statuses, saveEnabled) },
                { Fnv1a64.Hash(CURE), new CureEffect(hitPoints, statuses) }
            };
        }

        internal IReadOnlyDictionary<ulong, IItemEffect> Effects => m_Effects;
    }
}
