using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Store;

namespace RPGFramework.Core.Tests.Items
{
    /// <summary>A Potion whose effect allows it now and changes the member in record 1, asked about by the menu.</summary>
    internal sealed class WhenTheMenuAsksWhetherAnItemCanBeUsed
    {
        private IItemUseService m_Service;

        [SetUp]
        public void SetUp()
        {
            IMemoryService  memory    = ItemUses.Memory(ItemUses.POTIONS);
            IInventoryStore inventory = Inventories.Store(memory);
            FakeItemEffect  effect    = new FakeItemEffect(true, new[] { 1 }, 0);

            m_Service = ItemUses.Service(inventory, effect);
        }

        [Test]
        public void ThenOneUsableInTheMenuCanBe()
        {
            Assert.That(m_Service.CanUseInMenu(ItemUses.Potion(ItemTarget.One, true)), Is.True);
        }

        [Test]
        public void ThenOneNotUsableInTheMenuCannotBe()
        {
            Assert.That(m_Service.CanUseInMenu(ItemUses.Potion(ItemTarget.One, false)), Is.False);
        }

        [Test]
        public void ThenItChangesOnlyTheMembersItsEffectWould()
        {
            ItemDefinition potion = ItemUses.Potion(ItemTarget.One, true);

            Assert.That(m_Service.Changes(potion, 1), Is.True);
            Assert.That(m_Service.Changes(potion, 0), Is.False);
        }
    }
}
