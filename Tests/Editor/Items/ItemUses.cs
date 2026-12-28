using System;
using System.Collections.Generic;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Statuses;
using RPGFramework.Core.Tests.Store;
using RPGFramework.Hashing;

namespace RPGFramework.Core.Tests.Items
{
    /// <summary>
    /// Items used through the use service over a real inventory: three Potions in the first slot, which a game's heal uses
    /// on one member, and the effect database holding only the one effect each fixture gives it; or a Potion naming one
    /// of Core's effects, over the HP and the statuses a fixture gives.
    /// </summary>
    internal static class ItemUses
    {
        internal const ulong HEAL = 0x4EA1;

        internal const ushort POTIONS = 3;

        internal static IMemoryService Memory(ushort potions)
        {
            IMemoryService memory = Inventories.Memory(99);

            Inventories.Put(memory, 0, Inventories.POTION, potions, 0);

            return memory;
        }

        internal static IItemUseService Service(IInventoryStore inventory, IItemEffect heal)
        {
            EffectDatabase effects = new EffectDatabase();

            effects.Add(HEAL, heal);

            return Service(effects, inventory);
        }

        /// <summary>The service over the game's effects, with no one's HP or statuses and saving allowed, as Core's effects are not asked.</summary>
        internal static IItemUseService Service(IItemEffectDatabase effects, IInventoryStore inventory)
        {
            FakeHitPointStore    hitPoints   = new FakeHitPointStore(Array.Empty<int>(), Array.Empty<int>());
            FakeSaveEnabledStore saveEnabled = new FakeSaveEnabledStore(true);

            return Service(effects, inventory, hitPoints, saveEnabled);
        }

        /// <summary>The service over the game's effects and Core's, with everyone well.</summary>
        internal static IItemUseService Service(IItemEffectDatabase effects, IInventoryStore inventory, IHitPointStore hitPoints, ISaveEnabledStore saveEnabled)
        {
            return Service(effects, inventory, hitPoints, new StatusRoster().Store(FakeStatusDatabase.Usual()), saveEnabled);
        }

        /// <summary>The service over Core's effects, the game holding none, with everyone well.</summary>
        internal static IItemUseService CoreService(IInventoryStore inventory, IHitPointStore hitPoints, bool saveEnabled)
        {
            return CoreService(inventory, hitPoints, new StatusRoster().Store(FakeStatusDatabase.Usual()), saveEnabled);
        }

        /// <summary>The service over Core's effects, the game holding none, with the usual statuses.</summary>
        internal static IItemUseService CoreService(IInventoryStore inventory, IHitPointStore hitPoints, IStatusStore statuses, bool saveEnabled)
        {
            return Service(new NullItemEffectDatabase(), inventory, hitPoints, statuses, new FakeSaveEnabledStore(saveEnabled));
        }

        /// <summary>A Potion naming one of Core's effects, usable in the menu, with this target and these arguments.</summary>
        internal static ItemDefinition CorePotion(string effect, ItemTarget target, long first, long second)
        {
            ulong hash = Fnv1a64.Hash(effect);

            return new ItemDefinition(Inventories.POTION, 0, 0, 0, 0, 0, 0, 0, 0, true, false, hash, target, false, first, second, 0, 0);
        }

        /// <summary>A Potion healing with this target, usable in the menu or not.</summary>
        internal static ItemDefinition Potion(ItemTarget target, bool usableInMenu)
        {
            return new ItemDefinition(Inventories.POTION, 0, 0, 0, 0, 0, 0, 0, 0, usableInMenu, false, HEAL, target, false, 50, 0, 0, 0);
        }

        private static IItemUseService Service(IItemEffectDatabase effects, IInventoryStore inventory, IHitPointStore hitPoints, IStatusStore statuses, ISaveEnabledStore saveEnabled)
        {
            return new ItemUseService(effects, inventory, hitPoints, FakeStatusDatabase.Usual(), statuses, saveEnabled);
        }

        private sealed class EffectDatabase : IItemEffectDatabase
        {
            private readonly Dictionary<ulong, IItemEffect> m_Effects;

            internal EffectDatabase()
            {
                m_Effects = new Dictionary<ulong, IItemEffect>();
            }

            IReadOnlyDictionary<ulong, IItemEffect> IItemEffectDatabase.Effects => m_Effects;

            internal void Add(ulong effect, IItemEffect code)
            {
                m_Effects.Add(effect, code);
            }
        }
    }
}
