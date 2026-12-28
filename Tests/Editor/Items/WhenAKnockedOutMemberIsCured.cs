using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Statuses;
using RPGFramework.Core.Tests.Store;

namespace RPGFramework.Core.Tests.Items
{
    /// <summary>Core's Cure asked about a poisoned member who is knocked out.</summary>
    internal sealed class WhenAKnockedOutMemberIsCured
    {
        private const int MEMBER = 0;

        private IItemUseService m_Service;

        [SetUp]
        public void SetUp()
        {
            FakeHitPointStore hitPoints = new FakeHitPointStore(new[] { 0 }, new[] { 100 });
            IInventoryStore   inventory = Inventories.Store(ItemUses.Memory(ItemUses.POTIONS));
            IStatusStore      statuses  = new StatusRoster().Store(FakeStatusDatabase.Usual());

            statuses.SetStatus(MEMBER, FakeStatusDatabase.POISON, true);

            m_Service = ItemUses.CoreService(inventory, hitPoints, statuses, true);
        }

        [Test]
        public void ThenOneStatussCureWouldNotChangeThem()
        {
            ItemDefinition cure = ItemUses.CorePotion(CoreItemEffects.CURE, ItemTarget.One, unchecked((long)FakeStatusDatabase.POISON), 0);

            Assert.That(m_Service.Changes(cure, MEMBER), Is.False);
        }

        [Test]
        public void ThenEveryStatussCureWouldNotChangeThem()
        {
            ItemDefinition cure = ItemUses.CorePotion(CoreItemEffects.CURE, ItemTarget.One, 0, 0);

            Assert.That(m_Service.Changes(cure, MEMBER), Is.False);
        }
    }
}
