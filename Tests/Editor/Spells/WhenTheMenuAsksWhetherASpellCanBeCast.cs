using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Spells;

namespace RPGFramework.Core.Tests.Spells
{
    /// <summary>Mend, whose effect allows it now and changes the member in record 1, asked about by the menu.</summary>
    internal sealed class WhenTheMenuAsksWhetherASpellCanBeCast
    {
        private FakeSpellEffect m_Effect;

        [SetUp]
        public void SetUp()
        {
            m_Effect = new FakeSpellEffect(true, new[] { 1 }, 0);
        }

        [Test]
        public void ThenOneCastableInTheMenuCanBe()
        {
            ISpellCastService service = SpellCasts.Service(m_Effect, new FakeSpellProvider(true));
            SpellDefinition   mend    = SpellCasts.Mend(ItemTarget.One, true);

            Assert.That(service.CanCastInMenu(mend, SpellCasts.CASTER, SpellCasts.PLACE), Is.True);
        }

        [Test]
        public void ThenOneNotCastableInTheMenuCannotBe()
        {
            ISpellCastService service = SpellCasts.Service(m_Effect, new FakeSpellProvider(true));
            SpellDefinition   mend    = SpellCasts.Mend(ItemTarget.One, false);

            Assert.That(service.CanCastInMenu(mend, SpellCasts.CASTER, SpellCasts.PLACE), Is.False);
        }

        [Test]
        public void ThenOneTheCasterCannotCastNowCannotBe()
        {
            ISpellCastService service = SpellCasts.Service(m_Effect, new FakeSpellProvider(false));
            SpellDefinition   mend    = SpellCasts.Mend(ItemTarget.One, true);

            Assert.That(service.CanCastInMenu(mend, SpellCasts.CASTER, SpellCasts.PLACE), Is.False);
        }

        [Test]
        public void ThenItChangesOnlyTheMembersItsEffectWould()
        {
            ISpellCastService service = SpellCasts.Service(m_Effect, new FakeSpellProvider(true));
            SpellDefinition   mend    = SpellCasts.Mend(ItemTarget.One, true);

            Assert.That(service.Changes(mend, SpellCasts.CASTER, 1), Is.True);
            Assert.That(service.Changes(mend, SpellCasts.CASTER, 0), Is.False);
        }
    }
}
