using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Statuses;
using RPGFramework.Core.Tests.Store;

namespace RPGFramework.Core.Tests.Items
{
    /// <summary>Core's Heal used on two members at half their HP, one a zombie, whose status refuses healing, and one poisoned.</summary>
    internal sealed class WhenAMemberWhoRefusesHealingIsHealed
    {
        private const int ZOMBIE   = 0;
        private const int POISONED = 1;

        private FakeHitPointStore m_HitPoints;
        private IStatusStore      m_Statuses;
        private IItemUseService   m_Service;
        private ItemDefinition    m_Heal;

        [SetUp]
        public void SetUp()
        {
            IInventoryStore inventory = Inventories.Store(ItemUses.Memory(ItemUses.POTIONS));

            m_HitPoints = new FakeHitPointStore(new[] { 50, 50 }, new[] { 100, 100 });
            m_Statuses  = new StatusRoster().Store(FakeStatusDatabase.Usual());
            m_Service   = ItemUses.CoreService(inventory, m_HitPoints, m_Statuses, true);
            m_Heal      = ItemUses.CorePotion(CoreItemEffects.HEAL, ItemTarget.All, 30, 0);

            m_Statuses.SetStatus(ZOMBIE, FakeStatusDatabase.ZOMBIE, true);
            m_Statuses.SetStatus(POISONED, FakeStatusDatabase.POISON, true);

            m_Service.Use(m_Heal, new[] { ZOMBIE, POISONED });
        }

        [Test]
        public void ThenItWouldNotChangeThem()
        {
            Assert.That(m_Service.Changes(m_Heal, ZOMBIE), Is.False);
        }

        [Test]
        public void ThenTheirHpStaysAsItWas()
        {
            Assert.That(m_HitPoints.HitPoints(ZOMBIE), Is.EqualTo(50));
        }

        [Test]
        public void ThenOneWithAnotherStatusIsHealed()
        {
            Assert.That(m_HitPoints.HitPoints(POISONED), Is.EqualTo(80));
        }

        [Test]
        public void ThenTheHealCuresNoOne()
        {
            Assert.That(m_Statuses.HasStatus(POISONED, FakeStatusDatabase.POISON), Is.True);
        }

        [Test]
        public void ThenOnceCuredTheyAreHealed()
        {
            m_Statuses.SetStatus(ZOMBIE, FakeStatusDatabase.ZOMBIE, false);

            Assert.That(m_Service.Changes(m_Heal, ZOMBIE), Is.True);
        }
    }
}
