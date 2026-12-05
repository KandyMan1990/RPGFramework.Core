using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Spells;
using RPGFramework.Core.Tests.Items;

namespace RPGFramework.Core.Tests.Spells
{
    /// <summary>
    /// Spells naming Core's Heal, cast by the member in record 1, over three members: one standing at 40 of 100 HP, the
    /// caster knocked out, and one at 95 of 100.
    /// </summary>
    internal sealed class WhenCoresHealIsCast
    {
        private const int STANDING    = 0;
        private const int KNOCKED_OUT = 1;
        private const int NEARLY_FULL = 2;

        private FakeHitPointStore m_HitPoints;
        private ISpellCastService m_Service;

        [SetUp]
        public void SetUp()
        {
            m_HitPoints = new FakeHitPointStore(new[] { 40, 0, 95 }, new[] { 100, 100, 100 });
            m_Service   = SpellCasts.CoreService(m_HitPoints);
        }

        [Test]
        public void ThenItsAmountAndPercentAreAddedTogether()
        {
            m_Service.Cast(Heal(20, 25), SpellCasts.CASTER, SpellCasts.PLACE, new[] { STANDING });

            Assert.That(m_HitPoints.HitPoints(STANDING), Is.EqualTo(85));
        }

        [Test]
        public void ThenItStopsAtTheMaximum()
        {
            m_Service.Cast(Heal(50, 0), SpellCasts.CASTER, SpellCasts.PLACE, new[] { NEARLY_FULL });

            Assert.That(m_HitPoints.HitPoints(NEARLY_FULL), Is.EqualTo(100));
        }

        [Test]
        public void ThenTheKnockedOutAreNotChanged()
        {
            Assert.That(m_Service.Changes(Heal(50, 0), SpellCasts.CASTER, KNOCKED_OUT), Is.False);
        }

        private static SpellDefinition Heal(long amount, long percent)
        {
            return SpellCasts.CoreSpell(CoreItemEffects.HEAL, ItemTarget.One, amount, percent);
        }
    }
}
