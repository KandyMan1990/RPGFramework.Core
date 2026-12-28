using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Statuses;
using RPGFramework.Core.Tests.Store;

namespace RPGFramework.Core.Tests.Items
{
    /// <summary>One of three Potions naming Core's Cure, of Poison, used on a member who is poisoned and blind.</summary>
    internal sealed class WhenAMemberIsCured
    {
        private const int MEMBER = 0;

        private IStatusStore    m_Statuses;
        private IInventoryStore m_Inventory;
        private IItemUseService m_Service;
        private ItemDefinition  m_Cure;
        private bool            m_Changes;
        private ItemUseResult   m_Result;

        [SetUp]
        public void SetUp()
        {
            FakeHitPointStore hitPoints = new FakeHitPointStore(new[] { 100 }, new[] { 100 });

            m_Statuses  = new StatusRoster().Store(FakeStatusDatabase.Usual());
            m_Inventory = Inventories.Store(ItemUses.Memory(ItemUses.POTIONS));
            m_Service   = ItemUses.CoreService(m_Inventory, hitPoints, m_Statuses, true);
            m_Cure      = ItemUses.CorePotion(CoreItemEffects.CURE, ItemTarget.One, unchecked((long)FakeStatusDatabase.POISON), 0);

            m_Statuses.SetStatus(MEMBER, FakeStatusDatabase.POISON, true);
            m_Statuses.SetStatus(MEMBER, FakeStatusDatabase.BLIND, true);

            m_Changes = m_Service.Changes(m_Cure, MEMBER);
            m_Result  = m_Service.Use(m_Cure, new[] { MEMBER });
        }

        [Test]
        public void ThenItWouldChangeThem()
        {
            Assert.That(m_Changes, Is.True);
        }

        [Test]
        public void ThenTheStatusHasGone()
        {
            Assert.That(m_Statuses.HasStatus(MEMBER, FakeStatusDatabase.POISON), Is.False);
        }

        [Test]
        public void ThenTheyKeepTheirOther()
        {
            Assert.That(m_Statuses.HasStatus(MEMBER, FakeStatusDatabase.BLIND), Is.True);
        }

        [Test]
        public void ThenOneIsTakenAway()
        {
            Assert.That(m_Result.Used, Is.True);
            Assert.That(m_Inventory.GetItemCount(Inventories.POTION), Is.EqualTo(ItemUses.POTIONS - 1));
        }
    }
}
