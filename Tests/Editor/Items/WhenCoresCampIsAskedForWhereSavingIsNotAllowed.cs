using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Store;

namespace RPGFramework.Core.Tests.Items
{
    /// <summary>Potions naming Core's Camp, one usable anywhere and one not, where saving is not allowed.</summary>
    internal sealed class WhenCoresCampIsAskedForWhereSavingIsNotAllowed
    {
        private IItemUseService m_Service;

        [SetUp]
        public void SetUp()
        {
            IInventoryStore   inventory = Inventories.Store(ItemUses.Memory(ItemUses.POTIONS));
            FakeHitPointStore hitPoints = new FakeHitPointStore(new[] { 50 }, new[] { 100 });

            m_Service = ItemUses.CoreService(inventory, hitPoints, false);
        }

        [Test]
        public void ThenTheMenuCannotUseOne()
        {
            ItemDefinition camp = ItemUses.CorePotion(CoreItemEffects.CAMP, ItemTarget.All, 0, 0);

            Assert.That(m_Service.CanUseInMenu(camp), Is.False);
        }

        [Test]
        public void ThenTheMenuCanUseOneUsableAnywhere()
        {
            ItemDefinition camp = ItemUses.CorePotion(CoreItemEffects.CAMP, ItemTarget.All, 1, 0);

            Assert.That(m_Service.CanUseInMenu(camp), Is.True);
        }
    }
}
