using System.Collections.Generic;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Statuses;
using RPGFramework.Core.Store;
#if UNITY_EDITOR
using UnityEngine;
#endif

namespace RPGFramework.Core.Items
{
    /// <summary>
    /// The rules of using an item, whatever uses it: whether the menu can use it now, whether it would change a member,
    /// and using it, which takes one away when it changed anything. What it changes is its effect's: Core's own
    /// <c>Heal</c>, <c>Revive</c>, <c>Camp</c> and <c>Cure</c>, over the <see cref="IHitPointStore" /> and the
    /// <see cref="IStatusStore" />, or the game's code in its <see cref="IItemEffectDatabase" />. Core binds it.
    /// </summary>
    public interface IItemUseService
    {
        /// <summary>Whether the menu can use the item now: it is usable in the menu, the game has its effect, and the effect allows it.</summary>
        bool CanUseInMenu(ItemDefinition item);

        /// <summary>Whether using the item on the member in this roster record would change anything; false where the game has no code for its effect.</summary>
        bool Changes(ItemDefinition item, int record);

        /// <summary>
        /// Uses the item on each of these roster records it would change, or once on no one for an item whose target is
        /// <see cref="ItemTarget.None" />, and takes one away if it was used. Whether it can be used now is for the caller
        /// to have asked first; an item whose effect the game has no code for is not used. The outcome and the numbers are
        /// the first an effect answered.
        /// </summary>
        ItemUseResult Use(ItemDefinition item, int[] records);
    }

    internal sealed class ItemUseService : IItemUseService
    {
        private readonly IItemEffectDatabase                     m_EffectDatabase;
        private readonly IReadOnlyDictionary<ulong, IItemEffect> m_CoreEffects;
        private readonly IInventoryStore                         m_InventoryStore;

#if UNITY_EDITOR
        // Authoring only: each effect an item names that the game has no code for, logged the first time it is asked.
        private readonly HashSet<ulong> m_Unbound;
#endif

        internal ItemUseService(IItemEffectDatabase effectDatabase,
                                IInventoryStore     inventoryStore,
                                IHitPointStore      hitPoints,
                                IStatusDatabase     statusDatabase,
                                IStatusStore        statuses,
                                ISaveEnabledStore   saveEnabled)
        {
            StatusRules     rules       = new StatusRules(statusDatabase, statuses);
            CoreItemEffects coreEffects = new CoreItemEffects(hitPoints, statuses, rules, saveEnabled);

            m_EffectDatabase = effectDatabase;
            m_CoreEffects    = coreEffects.Effects;
            m_InventoryStore = inventoryStore;
#if UNITY_EDITOR
            m_Unbound = new HashSet<ulong>();
            WarnOfCoresNames();
#endif
        }

        bool IItemUseService.CanUseInMenu(ItemDefinition item)
        {
            return item.UsableInMenu && TryGetEffect(item, out IItemEffect effect) && effect.CanUse(item);
        }

        bool IItemUseService.Changes(ItemDefinition item, int record)
        {
            return TryGetEffect(item, out IItemEffect effect) && effect.Changes(item, record);
        }

        ItemUseResult IItemUseService.Use(ItemDefinition item, int[] records)
        {
            EffectResults results = new EffectResults(item.FirstArgument, item.SecondArgument);

            if (!TryGetEffect(item, out IItemEffect effect))
            {
                return ResultOf(results);
            }

            if (item.Target == ItemTarget.None)
            {
                results.Add(effect.Use(item, -1));
            }
            else
            {
                for (int i = 0; i < records.Length; i++)
                {
                    if (effect.Changes(item, records[i]))
                    {
                        results.Add(effect.Use(item, records[i]));
                    }
                }
            }

            if (results.Any)
            {
                m_InventoryStore.AddItem(item.Item, -1);
            }

            return ResultOf(results);
        }

        private static ItemUseResult ResultOf(EffectResults results)
        {
            return new ItemUseResult(results.Any, results.Outcome, results.FirstAmount, results.SecondAmount);
        }

        private bool TryGetEffect(ItemDefinition item, out IItemEffect effect)
        {
            if (m_CoreEffects.TryGetValue(item.Effect, out effect))
            {
                return true;
            }

            IReadOnlyDictionary<ulong, IItemEffect> effects = m_EffectDatabase.Effects;
            bool                                    bound   = effects.TryGetValue(item.Effect, out effect);

#if UNITY_EDITOR
            if (!bound && item.Effect != 0 && m_Unbound.Add(item.Effect))
            {
                Debug.LogWarning($"An item's effect, 0x{item.Effect:X16}, has no code in the game's {nameof(IItemEffectDatabase)}, so every item naming it is refused: bind an {nameof(IItemEffect)} under its name");
            }
#endif

            return bound;
        }

#if UNITY_EDITOR
        private void WarnOfCoresNames()
        {
            IReadOnlyDictionary<ulong, IItemEffect> effects = m_EffectDatabase.Effects;

            foreach (ulong name in m_CoreEffects.Keys)
            {
                if (effects.ContainsKey(name))
                {
                    Debug.LogWarning($"The game's {nameof(IItemEffectDatabase)} holds code for one of Core's effects, 0x{name:X16}, which Core's own answers: give the game's effect a name of its own");
                }
            }
        }
#endif
    }
}
