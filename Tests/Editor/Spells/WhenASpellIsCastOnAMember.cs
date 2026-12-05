using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Spells;

namespace RPGFramework.Core.Tests.Spells
{
    /// <summary>Mend cast by the member in record 1, from the fourth place of their list, on the member in record 2, whom its effect changes.</summary>
    internal sealed class WhenASpellIsCastOnAMember
    {
        private FakeSpellEffect   m_Effect;
        private FakeSpellProvider m_Provider;
        private SpellCastResult   m_Result;

        [SetUp]
        public void SetUp()
        {
            m_Effect   = new FakeSpellEffect(true, new[] { 2 }, 0);
            m_Provider = new FakeSpellProvider(true);

            ISpellCastService service = SpellCasts.Service(m_Effect, m_Provider);
            SpellDefinition   mend    = SpellCasts.Mend(ItemTarget.One, true);

            m_Result = service.Cast(mend, SpellCasts.CASTER, SpellCasts.PLACE, new[] { 2 });
        }

        [Test]
        public void ThenItIsCast()
        {
            Assert.That(m_Result.Cast, Is.True);
        }

        [Test]
        public void ThenItsEffectIsCastOnTheMember()
        {
            Assert.That(m_Effect.Targets, Is.EqualTo(new[] { 2 }));
        }

        [Test]
        public void ThenTheEffectIsToldTheCaster()
        {
            Assert.That(m_Effect.Casters, Is.EqualTo(new[] { SpellCasts.CASTER }));
        }

        [Test]
        public void ThenTheCasterPaysFromThePlace()
        {
            Assert.That(m_Provider.Payers, Is.EqualTo(new[] { SpellCasts.CASTER }));
            Assert.That(m_Provider.Places, Is.EqualTo(new[] { SpellCasts.PLACE }));
        }

        [Test]
        public void ThenThereIsNoOutcome()
        {
            Assert.That(m_Result.Outcome, Is.Zero);
        }
    }
}
