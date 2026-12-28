using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Statuses;
using RPGFramework.Core.Tests.Store;

namespace RPGFramework.Core.Tests.Items
{
    /// <summary>Core's Camp used on a member at their maximum HP but poisoned, and one knocked out and silenced.</summary>
    internal sealed class WhenThePartyCamps
    {
        private const int POISONED    = 0;
        private const int KNOCKED_OUT = 1;

        private FakeHitPointStore m_HitPoints;
        private IStatusStore      m_Statuses;
        private bool              m_ChangesThePoisoned;

        [SetUp]
        public void SetUp()
        {
            IInventoryStore inventory = Inventories.Store(ItemUses.Memory(ItemUses.POTIONS));

            m_HitPoints = new FakeHitPointStore(new[] { 100, 0 }, new[] { 100, 100 });
            m_Statuses  = new StatusRoster().Store(FakeStatusDatabase.Usual());

            m_Statuses.SetStatus(POISONED, FakeStatusDatabase.POISON, true);
            m_Statuses.SetStatus(KNOCKED_OUT, FakeStatusDatabase.SILENCE, true);

            IItemUseService service = ItemUses.CoreService(inventory, m_HitPoints, m_Statuses, true);
            ItemDefinition  camp    = ItemUses.CorePotion(CoreItemEffects.CAMP, ItemTarget.All, 0, 0);

            m_ChangesThePoisoned = service.Changes(camp, POISONED);

            service.Use(camp, new[] { POISONED, KNOCKED_OUT });
        }

        [Test]
        public void ThenOneAtTheirMaximumWithAStatusIsChanged()
        {
            Assert.That(m_ChangesThePoisoned, Is.True);
        }

        [Test]
        public void ThenNobodyHasAStatus()
        {
            Assert.That(m_Statuses.HasAnyStatus(POISONED) || m_Statuses.HasAnyStatus(KNOCKED_OUT), Is.False);
        }

        [Test]
        public void ThenTheKnockedOutRise()
        {
            Assert.That(m_HitPoints.HitPoints(KNOCKED_OUT), Is.EqualTo(100));
        }
    }
}
