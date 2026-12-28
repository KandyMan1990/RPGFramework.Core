using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Statuses;
using RPGFramework.Core.Tests.Store;

namespace RPGFramework.Core.Tests.Items
{
    /// <summary>A Potion naming Core's Cure, of Poison, for a member who is only blind and one who is well.</summary>
    internal sealed class WhenNobodyHasTheStatus
    {
        private const int BLIND = 0;
        private const int WELL  = 1;

        private IInventoryStore m_Inventory;
        private IItemUseService m_Service;
        private ItemDefinition  m_Cure;

        [SetUp]
        public void SetUp()
        {
            FakeHitPointStore hitPoints = new FakeHitPointStore(new[] { 50, 50 }, new[] { 100, 100 });
            IStatusStore      statuses  = new StatusRoster().Store(FakeStatusDatabase.Usual());

            m_Inventory = Inventories.Store(ItemUses.Memory(ItemUses.POTIONS));
            m_Service   = ItemUses.CoreService(m_Inventory, hitPoints, statuses, true);
            m_Cure      = ItemUses.CorePotion(CoreItemEffects.CURE, ItemTarget.One, unchecked((long)FakeStatusDatabase.POISON), 0);

            statuses.SetStatus(BLIND, FakeStatusDatabase.BLIND, true);
        }

        [Test]
        public void ThenItWouldChangeNeither()
        {
            Assert.That(m_Service.Changes(m_Cure, BLIND) || m_Service.Changes(m_Cure, WELL), Is.False);
        }

        [Test]
        public void ThenACureOfEveryStatusWouldChangeOnlyTheBlind()
        {
            ItemDefinition every = ItemUses.CorePotion(CoreItemEffects.CURE, ItemTarget.One, 0, 0);

            Assert.That(m_Service.Changes(every, BLIND), Is.True);
            Assert.That(m_Service.Changes(every, WELL), Is.False);
        }

        [Test]
        public void ThenNoneIsTakenAway()
        {
            m_Service.Use(m_Cure, new[] { BLIND, WELL });

            Assert.That(m_Inventory.GetItemCount(Inventories.POTION), Is.EqualTo(ItemUses.POTIONS));
        }
    }
}
