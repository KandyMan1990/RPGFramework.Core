using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Spells;

namespace RPGFramework.Core.Tests.Spells
{
    /// <summary>Mend, given 50, its effect changing the member in record 2 and saying it healed 20.</summary>
    internal sealed class WhenASpellsEffectReportsWhatItDid
    {
        [Test]
        public void ThenThatIsTheNumberTheSpellsTextShows()
        {
            Assert.That(Cast(2).FirstAmount, Is.EqualTo(20));
        }

        [Test]
        public void ThenItIsTheSpellsOwnWhereNoOneIsChanged()
        {
            SpellCastResult result = Cast(1);

            Assert.That(result.Cast, Is.False);
            Assert.That(result.FirstAmount, Is.EqualTo(50));
        }

        private static SpellCastResult Cast(int record)
        {
            FakeSpellEffect   effect  = new FakeSpellEffect(true, new[] { 2 }, new EffectResult(20));
            ISpellCastService service = SpellCasts.Service(effect, new FakeSpellProvider(true));

            return service.Cast(SpellCasts.Mend(ItemTarget.One, true), SpellCasts.CASTER, SpellCasts.PLACE, new[] { record });
        }
    }
}
