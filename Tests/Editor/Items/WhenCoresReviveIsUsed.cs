using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Store;

namespace RPGFramework.Core.Tests.Items
{
    /// <summary>
    /// Potions naming Core's Revive, over three members: one knocked out of 80 HP, one standing at 30 of 80, and one
    /// knocked out of 5.
    /// </summary>
    internal sealed class WhenCoresReviveIsUsed
    {
        private const int KNOCKED_OUT = 0;
        private const int STANDING    = 1;
        private const int FRAIL       = 2;

        private FakeHitPointStore m_HitPoints;
        private IItemUseService   m_Service;

        [SetUp]
        public void SetUp()
        {
            IInventoryStore inventory = Inventories.Store(ItemUses.Memory(ItemUses.POTIONS));

            m_HitPoints = new FakeHitPointStore(new[] { 0, 30, 0 }, new[] { 80, 80, 5 });
            m_Service   = ItemUses.CoreService(inventory, m_HitPoints, true);
        }

        [Test]
        public void ThenTheKnockedOutRiseWithTheirShare()
        {
            m_Service.Use(Revive(1, 8), new[] { KNOCKED_OUT });

            Assert.That(m_HitPoints.HitPoints(KNOCKED_OUT), Is.EqualTo(10));
        }

        [Test]
        public void ThenAShareOfAllIsTheMaximum()
        {
            m_Service.Use(Revive(1, 1), new[] { KNOCKED_OUT });

            Assert.That(m_HitPoints.HitPoints(KNOCKED_OUT), Is.EqualTo(80));
        }

        [Test]
        public void ThenTheyRiseWithAtLeastOne()
        {
            m_Service.Use(Revive(1, 8), new[] { FRAIL });

            Assert.That(m_HitPoints.HitPoints(FRAIL), Is.EqualTo(1));
        }

        [Test]
        public void ThenTheStandingAreNotChanged()
        {
            Assert.That(m_Service.Changes(Revive(1, 8), STANDING), Is.False);
        }

        private static ItemDefinition Revive(long share, long of)
        {
            return ItemUses.CorePotion(CoreItemEffects.REVIVE, ItemTarget.One, share, of);
        }
    }
}
