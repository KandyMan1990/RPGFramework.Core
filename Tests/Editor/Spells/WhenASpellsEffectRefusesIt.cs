using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Spells;

namespace RPGFramework.Core.Tests.Spells
{
    /// <summary>Mend, castable in the menu and by its caster, whose effect refuses it now, as a seal would.</summary>
    internal sealed class WhenASpellsEffectRefusesIt
    {
        private ISpellCastService m_Service;

        [SetUp]
        public void SetUp()
        {
            FakeSpellEffect effect = new FakeSpellEffect(false, new[] { 1 }, 0);

            m_Service = SpellCasts.Service(effect, new FakeSpellProvider(true));
        }

        [Test]
        public void ThenTheMenuCannotCastIt()
        {
            SpellDefinition mend = SpellCasts.Mend(ItemTarget.One, true);

            Assert.That(m_Service.CanCastInMenu(mend, SpellCasts.CASTER, SpellCasts.PLACE), Is.False);
        }
    }
}
