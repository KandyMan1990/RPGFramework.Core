using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Store;

namespace RPGFramework.Core.Tests.Items
{
    /// <summary>
    /// A Potion naming Core's Camp, used on all, where saving is allowed, over three members of 100 HP: one knocked out,
    /// one at 50 and one at the maximum.
    /// </summary>
    internal sealed class WhenCoresCampIsUsed
    {
        private const int KNOCKED_OUT = 0;
        private const int HURT        = 1;
        private const int WHOLE       = 2;

        private FakeHitPointStore m_HitPoints;
        private IItemUseService   m_Service;
        private ItemDefinition    m_Camp;

        [SetUp]
        public void SetUp()
        {
            IInventoryStore inventory = Inventories.Store(ItemUses.Memory(ItemUses.POTIONS));

            m_HitPoints = new FakeHitPointStore(new[] { 0, 50, 100 }, new[] { 100, 100, 100 });
            m_Service   = ItemUses.CoreService(inventory, m_HitPoints, true);
            m_Camp      = ItemUses.CorePotion(CoreItemEffects.CAMP, ItemTarget.All, 0, 0);
        }

        [Test]
        public void ThenTheMenuCanUseIt()
        {
            Assert.That(m_Service.CanUseInMenu(m_Camp), Is.True);
        }

        [Test]
        public void ThenEveryoneIsAtTheirMaximum()
        {
            m_Service.Use(m_Camp, new[] { KNOCKED_OUT, HURT, WHOLE });

            int[] hitPoints = { m_HitPoints.HitPoints(KNOCKED_OUT), m_HitPoints.HitPoints(HURT), m_HitPoints.HitPoints(WHOLE) };

            Assert.That(hitPoints, Is.EqualTo(new[] { 100, 100, 100 }));
        }

        [Test]
        public void ThenTheKnockedOutAreChanged()
        {
            Assert.That(m_Service.Changes(m_Camp, KNOCKED_OUT), Is.True);
        }

        [Test]
        public void ThenOneAtTheMaximumIsNotChanged()
        {
            Assert.That(m_Service.Changes(m_Camp, WHOLE), Is.False);
        }
    }
}
