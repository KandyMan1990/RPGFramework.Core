using System;
using System.Collections.Generic;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Spells;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Items;
using RPGFramework.Hashing;

namespace RPGFramework.Core.Tests.Spells
{
    /// <summary>
    /// Spells cast through the cast service: Mend, a game's heal the effect database holds alone, cast by the member in
    /// <see cref="CASTER" /> from <see cref="PLACE" /> of their list; or a spell naming one of Core's effects, over the HP
    /// a fixture gives.
    /// </summary>
    internal static class SpellCasts
    {
        internal const ulong MEND   = 0x3E4D;
        internal const ulong HEAL   = 0x4EA1;
        internal const int   CASTER = 1;
        internal const int   PLACE  = 3;

        internal static ISpellCastService Service(ISpellEffect heal, ISpellProvider provider)
        {
            return Service(new EffectDatabase(HEAL, heal), provider);
        }

        /// <summary>The service over the game's effects, with no one's HP, as Core's effects are not asked.</summary>
        internal static ISpellCastService Service(ISpellEffectDatabase effects, ISpellProvider provider)
        {
            FakeHitPointStore hitPoints = new FakeHitPointStore(Array.Empty<int>(), Array.Empty<int>());

            return new SpellCastService(effects, provider, hitPoints);
        }

        /// <summary>The service over Core's effects, the game holding none and every member able to cast.</summary>
        internal static ISpellCastService CoreService(IHitPointStore hitPoints)
        {
            return new SpellCastService(new NullSpellEffectDatabase(), new FakeSpellProvider(true), hitPoints);
        }

        /// <summary>Mend, healing with this target, castable in the menu or not.</summary>
        internal static SpellDefinition Mend(ItemTarget target, bool usableInMenu)
        {
            return new SpellDefinition(MEND, 0, 0, 0, 0, 0, 0, usableInMenu, true, HEAL, target, false, 50, 0, 0);
        }

        /// <summary>A spell naming one of Core's effects, castable in the menu, with this target and these arguments.</summary>
        internal static SpellDefinition CoreSpell(string effect, ItemTarget target, long first, long second)
        {
            ulong hash = Fnv1a64.Hash(effect);

            return new SpellDefinition(MEND, 0, 0, 0, 0, 0, 0, true, true, hash, target, false, first, second, 0);
        }

        internal sealed class EffectDatabase : ISpellEffectDatabase
        {
            private readonly Dictionary<ulong, ISpellEffect> m_Effects;

            internal EffectDatabase(ulong effect, ISpellEffect code)
            {
                m_Effects = new Dictionary<ulong, ISpellEffect> { { effect, code } };
            }

            IReadOnlyDictionary<ulong, ISpellEffect> ISpellEffectDatabase.Effects => m_Effects;
        }
    }
}
