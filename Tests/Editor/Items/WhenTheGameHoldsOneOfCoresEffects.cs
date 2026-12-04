using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Store;
using RPGFramework.Hashing;
using UnityEngine;
using UnityEngine.TestTools;

namespace RPGFramework.Core.Tests.Items
{
    /// <summary>The game's effect database holding code of its own under Core's Heal, over one member at 40 of 100 HP.</summary>
    internal sealed class WhenTheGameHoldsOneOfCoresEffects
    {
        private IInventoryStore     m_Inventory;
        private FakeHitPointStore   m_HitPoints;
        private FakeItemEffect      m_GamesHeal;
        private IItemEffectDatabase m_Effects;

        [SetUp]
        public void SetUp()
        {
            m_Inventory = Inventories.Store(ItemUses.Memory(ItemUses.POTIONS));
            m_HitPoints = new FakeHitPointStore(new[] { 40 }, new[] { 100 });
            m_GamesHeal = new FakeItemEffect(true, new[] { 0 }, 0);
            m_Effects   = new EffectDatabase(Fnv1a64.Hash(CoreItemEffects.HEAL), m_GamesHeal);
        }

        [Test]
        public void ThenItIsWarnedOf()
        {
            LogAssert.Expect(LogType.Warning, new Regex("holds code for one of Core's effects"));

            ItemUseService service = new ItemUseService(m_Effects, m_Inventory, m_HitPoints, new FakeSaveEnabledStore(true));
        }

        [Test]
        public void ThenCoresCodeAnswers()
        {
            IItemUseService service = new ItemUseService(m_Effects, m_Inventory, m_HitPoints, new FakeSaveEnabledStore(true));
            ItemDefinition  heal    = ItemUses.CorePotion(CoreItemEffects.HEAL, ItemTarget.One, 50, 0);

            service.Use(heal, new[] { 0 });

            Assert.That(m_HitPoints.HitPoints(0), Is.EqualTo(90));
            Assert.That(m_GamesHeal.Used, Is.Empty);
        }

        private sealed class EffectDatabase : IItemEffectDatabase
        {
            private readonly Dictionary<ulong, IItemEffect> m_Effects;

            internal EffectDatabase(ulong effect, IItemEffect code)
            {
                m_Effects = new Dictionary<ulong, IItemEffect> { { effect, code } };
            }

            IReadOnlyDictionary<ulong, IItemEffect> IItemEffectDatabase.Effects => m_Effects;
        }
    }
}
