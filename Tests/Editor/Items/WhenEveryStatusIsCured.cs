using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Statuses;
using RPGFramework.Core.Tests.Store;

namespace RPGFramework.Core.Tests.Items
{
    /// <summary>A Potion naming Core's Cure, of every status, used on a member who is poisoned, blind and silenced.</summary>
    internal sealed class WhenEveryStatusIsCured
    {
        private const int MEMBER = 1;
        private const int OTHER  = 0;

        private IStatusStore m_Statuses;

        [SetUp]
        public void SetUp()
        {
            FakeHitPointStore hitPoints = new FakeHitPointStore(new[] { 100, 100 }, new[] { 100, 100 });
            IInventoryStore   inventory = Inventories.Store(ItemUses.Memory(ItemUses.POTIONS));

            m_Statuses = new StatusRoster().Store(FakeStatusDatabase.Usual());

            m_Statuses.SetStatus(OTHER, FakeStatusDatabase.POISON, true);
            m_Statuses.SetStatus(MEMBER, FakeStatusDatabase.POISON, true);
            m_Statuses.SetStatus(MEMBER, FakeStatusDatabase.BLIND, true);
            m_Statuses.SetStatus(MEMBER, FakeStatusDatabase.SILENCE, true);

            IItemUseService service = ItemUses.CoreService(inventory, hitPoints, m_Statuses, true);
            ItemDefinition  cure    = ItemUses.CorePotion(CoreItemEffects.CURE, ItemTarget.One, 0, 0);

            service.Use(cure, new[] { MEMBER });
        }

        [Test]
        public void ThenTheyHaveNone()
        {
            Assert.That(m_Statuses.HasAnyStatus(MEMBER), Is.False);
        }

        [Test]
        public void ThenSomeoneElseKeepsTheirs()
        {
            Assert.That(m_Statuses.HasStatus(OTHER, FakeStatusDatabase.POISON), Is.True);
        }
    }
}
