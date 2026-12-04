using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Store;

namespace RPGFramework.Core.Tests.Items
{
    /// <summary>
    /// Potions naming Core's Heal, over four members of 100 HP: one at 40, one knocked out, one at the maximum and one
    /// at 70.
    /// </summary>
    internal sealed class WhenCoresHealIsUsed
    {
        private const int HURT        = 0;
        private const int KNOCKED_OUT = 1;
        private const int WHOLE       = 2;
        private const int NEARLY      = 3;

        private FakeHitPointStore m_HitPoints;
        private IItemUseService   m_Service;

        [SetUp]
        public void SetUp()
        {
            IInventoryStore inventory = Inventories.Store(ItemUses.Memory(ItemUses.POTIONS));

            m_HitPoints = new FakeHitPointStore(new[] { 40, 0, 100, 70 }, new[] { 100, 100, 100, 100 });
            m_Service   = ItemUses.CoreService(inventory, m_HitPoints, true);
        }

        [Test]
        public void ThenItHealsItsAmount()
        {
            m_Service.Use(Heal(50, 0), new[] { HURT });

            Assert.That(m_HitPoints.HitPoints(HURT), Is.EqualTo(90));
        }

        [Test]
        public void ThenItHealsItsPercentOfTheMaximum()
        {
            m_Service.Use(Heal(0, 25), new[] { HURT });

            Assert.That(m_HitPoints.HitPoints(HURT), Is.EqualTo(65));
        }

        [Test]
        public void ThenItHealsBothTogether()
        {
            m_Service.Use(Heal(10, 25), new[] { HURT });

            Assert.That(m_HitPoints.HitPoints(HURT), Is.EqualTo(75));
        }

        [Test]
        public void ThenAHundredPercentHealsFully()
        {
            m_Service.Use(Heal(0, 100), new[] { HURT });

            Assert.That(m_HitPoints.HitPoints(HURT), Is.EqualTo(100));
        }

        [Test]
        public void ThenItStopsAtTheMaximum()
        {
            m_Service.Use(Heal(50, 0), new[] { NEARLY });

            Assert.That(m_HitPoints.HitPoints(NEARLY), Is.EqualTo(100));
        }

        [Test]
        public void ThenItDoesNotChangeTheKnockedOut()
        {
            Assert.That(m_Service.Changes(Heal(50, 0), KNOCKED_OUT), Is.False);
        }

        [Test]
        public void ThenItDoesNotChangeOneAtTheMaximum()
        {
            Assert.That(m_Service.Changes(Heal(50, 0), WHOLE), Is.False);
        }

        private static ItemDefinition Heal(long amount, long percent)
        {
            return ItemUses.CorePotion(CoreItemEffects.HEAL, ItemTarget.One, amount, percent);
        }
    }
}
