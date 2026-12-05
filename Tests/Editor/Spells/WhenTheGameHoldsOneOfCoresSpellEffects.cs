using System.Text.RegularExpressions;
using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Spells;
using RPGFramework.Core.Tests.Items;
using RPGFramework.Hashing;
using UnityEngine;
using UnityEngine.TestTools;

namespace RPGFramework.Core.Tests.Spells
{
    /// <summary>The game's spell effect database holding code of its own under Core's Heal, over one member at 40 of 100 HP.</summary>
    internal sealed class WhenTheGameHoldsOneOfCoresSpellEffects
    {
        private FakeHitPointStore    m_HitPoints;
        private FakeSpellEffect      m_GamesHeal;
        private ISpellEffectDatabase m_Effects;

        [SetUp]
        public void SetUp()
        {
            m_HitPoints = new FakeHitPointStore(new[] { 40 }, new[] { 100 });
            m_GamesHeal = new FakeSpellEffect(true, new[] { 0 }, 0);
            m_Effects   = new SpellCasts.EffectDatabase(Fnv1a64.Hash(CoreItemEffects.HEAL), m_GamesHeal);
        }

        [Test]
        public void ThenItIsWarnedOf()
        {
            LogAssert.Expect(LogType.Warning, new Regex("holds code for one of Core's effects"));

            SpellCastService service = new SpellCastService(m_Effects, new FakeSpellProvider(true), m_HitPoints);
        }

        [Test]
        public void ThenCoresCodeAnswers()
        {
            ISpellCastService service = new SpellCastService(m_Effects, new FakeSpellProvider(true), m_HitPoints);
            SpellDefinition   heal    = SpellCasts.CoreSpell(CoreItemEffects.HEAL, ItemTarget.One, 50, 0);

            service.Cast(heal, SpellCasts.CASTER, SpellCasts.PLACE, new[] { 0 });

            Assert.That(m_HitPoints.HitPoints(0), Is.EqualTo(90));
            Assert.That(m_GamesHeal.Targets, Is.Empty);
        }
    }
}
