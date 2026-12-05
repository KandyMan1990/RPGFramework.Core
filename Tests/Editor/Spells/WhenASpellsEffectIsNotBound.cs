using System.Text.RegularExpressions;
using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Spells;
using UnityEngine;
using UnityEngine.TestTools;

namespace RPGFramework.Core.Tests.Spells
{
    /// <summary>Mend, whose effect the game has no code for: the effect database is Core's, holding none.</summary>
    internal sealed class WhenASpellsEffectIsNotBound
    {
        private FakeSpellProvider m_Provider;
        private ISpellCastService m_Service;
        private SpellDefinition   m_Mend;

        [SetUp]
        public void SetUp()
        {
            m_Provider = new FakeSpellProvider(true);
            m_Service  = SpellCasts.Service(new NullSpellEffectDatabase(), m_Provider);
            m_Mend     = SpellCasts.Mend(ItemTarget.One, true);
        }

        [Test]
        public void ThenTheEffectIsLogged()
        {
            LogAssert.Expect(LogType.Warning, new Regex("has no code in the game's ISpellEffectDatabase"));

            m_Service.CanCastInMenu(m_Mend, SpellCasts.CASTER, SpellCasts.PLACE);
        }

        [Test]
        public void ThenTheMenuCannotCastIt()
        {
            Assert.That(m_Service.CanCastInMenu(m_Mend, SpellCasts.CASTER, SpellCasts.PLACE), Is.False);
        }

        [Test]
        public void ThenCastingItDoesNothing()
        {
            SpellCastResult result = m_Service.Cast(m_Mend, SpellCasts.CASTER, SpellCasts.PLACE, new[] { 0 });

            Assert.That(result.Cast, Is.False);
            Assert.That(m_Provider.Payers, Is.Empty);
        }
    }
}
