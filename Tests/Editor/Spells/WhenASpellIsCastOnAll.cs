using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Spells;

namespace RPGFramework.Core.Tests.Spells
{
    /// <summary>Mend cast on all of records 0, 1 and 2, its effect changing 0 and 2 and answering an outcome of 4.</summary>
    internal sealed class WhenASpellIsCastOnAll
    {
        private const byte OUTCOME = 4;

        private FakeSpellEffect   m_Effect;
        private FakeSpellProvider m_Provider;
        private SpellCastResult   m_Result;

        [SetUp]
        public void SetUp()
        {
            m_Effect   = new FakeSpellEffect(true, new[] { 0, 2 }, OUTCOME);
            m_Provider = new FakeSpellProvider(true);

            ISpellCastService service = SpellCasts.Service(m_Effect, m_Provider);
            SpellDefinition   mend    = SpellCasts.Mend(ItemTarget.All, true);

            m_Result = service.Cast(mend, SpellCasts.CASTER, SpellCasts.PLACE, new[] { 0, 1, 2 });
        }

        [Test]
        public void ThenItIsCastOnEachMemberItWouldChange()
        {
            Assert.That(m_Effect.Targets, Is.EqualTo(new[] { 0, 2 }));
        }

        [Test]
        public void ThenTheCasterPaysOnce()
        {
            Assert.That(m_Provider.Payers, Is.EqualTo(new[] { SpellCasts.CASTER }));
        }

        [Test]
        public void ThenTheEffectsOutcomeComesBack()
        {
            Assert.That(m_Result.Outcome, Is.EqualTo(OUTCOME));
        }
    }
}
