using System;
using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Spells;

namespace RPGFramework.Core.Tests.Spells
{
    /// <summary>Mend cast on all of records 0 and 1, neither of whom its effect would change.</summary>
    internal sealed class WhenASpellChangesNoOne
    {
        private FakeSpellEffect   m_Effect;
        private FakeSpellProvider m_Provider;
        private SpellCastResult   m_Result;

        [SetUp]
        public void SetUp()
        {
            m_Effect   = new FakeSpellEffect(true, Array.Empty<int>(), 0);
            m_Provider = new FakeSpellProvider(true);

            ISpellCastService service = SpellCasts.Service(m_Effect, m_Provider);
            SpellDefinition   mend    = SpellCasts.Mend(ItemTarget.All, true);

            m_Result = service.Cast(mend, SpellCasts.CASTER, SpellCasts.PLACE, new[] { 0, 1 });
        }

        [Test]
        public void ThenItIsNotCast()
        {
            Assert.That(m_Result.Cast, Is.False);
            Assert.That(m_Effect.Targets, Is.Empty);
        }

        [Test]
        public void ThenTheCasterDoesNotPay()
        {
            Assert.That(m_Provider.Payers, Is.Empty);
        }
    }
}
