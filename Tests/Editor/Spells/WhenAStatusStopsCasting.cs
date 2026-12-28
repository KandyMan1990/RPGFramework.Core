using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Spells;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Items;
using RPGFramework.Core.Tests.Statuses;

namespace RPGFramework.Core.Tests.Spells
{
    /// <summary>
    /// A spell naming Core's Cure asked for by a silenced caster, whose status stops them casting, and one who is poisoned.
    /// </summary>
    internal sealed class WhenAStatusStopsCasting
    {
        private const int SILENCED = 0;
        private const int POISONED = 1;

        private IStatusStore      m_Statuses;
        private ISpellCastService m_Service;
        private SpellDefinition   m_Cure;

        [SetUp]
        public void SetUp()
        {
            FakeHitPointStore hitPoints = new FakeHitPointStore(new[] { 100, 100 }, new[] { 100, 100 });

            m_Statuses = new StatusRoster().Store(FakeStatusDatabase.Usual());
            m_Service  = SpellCasts.CoreService(hitPoints, m_Statuses);
            m_Cure     = SpellCasts.CoreSpell(CoreItemEffects.CURE, ItemTarget.One, unchecked((long)FakeStatusDatabase.SILENCE), 0);

            m_Statuses.SetStatus(SILENCED, FakeStatusDatabase.SILENCE, true);
            m_Statuses.SetStatus(POISONED, FakeStatusDatabase.POISON, true);
        }

        [Test]
        public void ThenTheyCanCastNothing()
        {
            Assert.That(m_Service.CanCastInMenu(m_Cure, SILENCED, SpellCasts.PLACE), Is.False);
        }

        [Test]
        public void ThenOneWithAnotherStatusCan()
        {
            Assert.That(m_Service.CanCastInMenu(m_Cure, POISONED, SpellCasts.PLACE), Is.True);
        }

        [Test]
        public void ThenSomeoneElsesCureLetsThemCast()
        {
            m_Service.Cast(m_Cure, POISONED, SpellCasts.PLACE, new[] { SILENCED });

            Assert.That(m_Service.CanCastInMenu(m_Cure, SILENCED, SpellCasts.PLACE), Is.True);
        }
    }
}
