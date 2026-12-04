using System.Collections.Generic;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Store;

namespace RPGFramework.Core.Tests.Items
{
    /// <summary>
    /// Items used through the use service over a real inventory: three Potions in the first slot, which a Heal uses on one
    /// member, and the effect database holding only the one effect each fixture gives it.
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

            return new ItemUseService(effects, inventory);
        }

        /// <summary>A Potion healing with this target, usable in the menu or not.</summary>
        internal static ItemDefinition Potion(ItemTarget target, bool usableInMenu)
        {
            return new ItemDefinition(Inventories.POTION, 0, 0, 0, usableInMenu, false, HEAL, target, false, 50, 0, 0, 0);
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
