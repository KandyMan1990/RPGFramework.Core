using System.Collections.Generic;
using RPGFramework.Core.Items;
using RPGFramework.Core.Statuses;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;

namespace RPGFramework.Core.Spells
{
    /// <summary>
    /// The spell effects Core has code for, by their names' hashes, answered before the game's: its item effects' heal, revive
    /// and cure, the same whoever casts them. A camp is something a party uses, not casts, so it is an item's alone.
    /// </summary>
    internal sealed class CoreSpellEffects
    {
        private readonly Dictionary<ulong, ISpellEffect> m_Effects;

        internal CoreSpellEffects(IHitPointStore hitPoints, IStatusStore statuses, StatusRules rules)
        {
            m_Effects = new Dictionary<ulong, ISpellEffect>
            {
                { Fnv1a64.Hash(CoreItemEffects.HEAL), new HealEffect(hitPoints, rules) },
                { Fnv1a64.Hash(CoreItemEffects.REVIVE), new ReviveEffect(hitPoints, statuses) },
                { Fnv1a64.Hash(CoreItemEffects.CURE), new CureEffect(hitPoints, statuses) }
            };
        }

        internal IReadOnlyDictionary<ulong, ISpellEffect> Effects => m_Effects;
    }
}
