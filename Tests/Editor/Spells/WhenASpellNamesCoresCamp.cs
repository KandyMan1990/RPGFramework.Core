using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Spells;
using RPGFramework.Core.Tests.Items;

namespace RPGFramework.Core.Tests.Spells
{
    /// <summary>
    /// A spell naming Camp, Core's for an item alone, cast on a member at 40 of 100 HP, the game holding no code of its
    /// own for it.
    /// </summary>
    internal sealed class WhenASpellNamesCoresCamp
    {
        private FakeHitPointStore m_HitPoints;
        private ISpellCastService m_Service;
        private SpellDefinition   m_Camp;

        [SetUp]
        public void SetUp()
        {
            m_HitPoints = new FakeHitPointStore(new[] { 40 }, new[] { 100 });
            m_Service   = SpellCasts.CoreService(m_HitPoints);
            m_Camp      = SpellCasts.CoreSpell(CoreItemEffects.CAMP, ItemTarget.All, 1, 0);
        }

        [Test]
        public void ThenTheMenuCannotCastIt()
        {
            Assert.That(m_Service.CanCastInMenu(m_Camp, SpellCasts.CASTER, SpellCasts.PLACE), Is.False);
        }

        [Test]
        public void ThenCastingItChangesNoOne()
        {
            m_Service.Cast(m_Camp, SpellCasts.CASTER, SpellCasts.PLACE, new[] { 0 });

            Assert.That(m_HitPoints.HitPoints(0), Is.EqualTo(40));
        }
    }
}
