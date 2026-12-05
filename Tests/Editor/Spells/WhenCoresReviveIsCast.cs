using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Spells;
using RPGFramework.Core.Tests.Items;

namespace RPGFramework.Core.Tests.Spells
{
    /// <summary>Spells naming Core's Revive, over two members: one knocked out of 80 HP, and one standing at 30 of 80.</summary>
    internal sealed class WhenCoresReviveIsCast
    {
        private const int KNOCKED_OUT = 0;
        private const int STANDING    = 1;

        private FakeHitPointStore m_HitPoints;
        private ISpellCastService m_Service;

        [SetUp]
        public void SetUp()
        {
            m_HitPoints = new FakeHitPointStore(new[] { 0, 30 }, new[] { 80, 80 });
            m_Service   = SpellCasts.CoreService(m_HitPoints);
        }

        [Test]
        public void ThenTheKnockedOutRiseWithTheirShare()
        {
            m_Service.Cast(Revive(1, 8), SpellCasts.CASTER, SpellCasts.PLACE, new[] { KNOCKED_OUT });

            Assert.That(m_HitPoints.HitPoints(KNOCKED_OUT), Is.EqualTo(10));
        }

        [Test]
        public void ThenTheStandingAreNotChanged()
        {
            Assert.That(m_Service.Changes(Revive(1, 8), SpellCasts.CASTER, STANDING), Is.False);
        }

        private static SpellDefinition Revive(long share, long of)
        {
            return SpellCasts.CoreSpell(CoreItemEffects.REVIVE, ItemTarget.One, share, of);
        }
    }
}
