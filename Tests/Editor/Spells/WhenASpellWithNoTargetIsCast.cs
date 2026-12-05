using System;
using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Spells;

namespace RPGFramework.Core.Tests.Spells
{
    /// <summary>A spell cast on no one, whose effect changes no member and answers an outcome of 7, as one leaving the menu would.</summary>
    internal sealed class WhenASpellWithNoTargetIsCast
    {
        private const byte OUTCOME = 7;

        private FakeSpellEffect   m_Effect;
        private FakeSpellProvider m_Provider;
        private SpellCastResult   m_Result;

        [SetUp]
        public void SetUp()
        {
            m_Effect   = new FakeSpellEffect(true, Array.Empty<int>(), OUTCOME);
            m_Provider = new FakeSpellProvider(true);

            ISpellCastService service = SpellCasts.Service(m_Effect, m_Provider);
            SpellDefinition   spell   = SpellCasts.Mend(ItemTarget.None, true);

            m_Result = service.Cast(spell, SpellCasts.CASTER, SpellCasts.PLACE, Array.Empty<int>());
        }

        [Test]
        public void ThenItIsCastOnNoOne()
        {
            Assert.That(m_Effect.Targets, Is.EqualTo(new[] { -1 }));
        }

        [Test]
        public void ThenTheCasterPays()
        {
            Assert.That(m_Result.Cast, Is.True);
            Assert.That(m_Provider.Payers, Is.EqualTo(new[] { SpellCasts.CASTER }));
        }

        [Test]
        public void ThenItsOutcomeComesBack()
        {
            Assert.That(m_Result.Outcome, Is.EqualTo(OUTCOME));
        }
    }
}
