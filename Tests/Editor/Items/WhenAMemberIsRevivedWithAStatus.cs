using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Statuses;
using RPGFramework.Core.Tests.Store;

namespace RPGFramework.Core.Tests.Items
{
    /// <summary>Core's Revive, a quarter of their maximum, used on a member knocked out while poisoned and a zombie.</summary>
    internal sealed class WhenAMemberIsRevivedWithAStatus
    {
        private const int MEMBER = 0;

        private FakeHitPointStore m_HitPoints;
        private IStatusStore      m_Statuses;

        [SetUp]
        public void SetUp()
        {
            IInventoryStore inventory = Inventories.Store(ItemUses.Memory(ItemUses.POTIONS));

            m_HitPoints = new FakeHitPointStore(new[] { 0 }, new[] { 100 });
            m_Statuses  = new StatusRoster().Store(FakeStatusDatabase.Usual());

            m_Statuses.SetStatus(MEMBER, FakeStatusDatabase.POISON, true);
            m_Statuses.SetStatus(MEMBER, FakeStatusDatabase.ZOMBIE, true);

            IItemUseService service = ItemUses.CoreService(inventory, m_HitPoints, m_Statuses, true);
            ItemDefinition  revive  = ItemUses.CorePotion(CoreItemEffects.REVIVE, ItemTarget.One, 1, 4);

            service.Use(revive, new[] { MEMBER });
        }

        [Test]
        public void ThenTheyRise()
        {
            Assert.That(m_HitPoints.HitPoints(MEMBER), Is.EqualTo(25));
        }

        [Test]
        public void ThenTheyHaveNoStatus()
        {
            Assert.That(m_Statuses.HasAnyStatus(MEMBER), Is.False);
        }
    }
}
