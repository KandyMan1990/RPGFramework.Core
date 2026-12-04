using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Store;

namespace RPGFramework.Core.Tests.Items
{
    /// <summary>A Potion whose effect does not allow it now, as a camp away from a save point.</summary>
    internal sealed class WhenAnItemsEffectRefusesIt
    {
        private IItemUseService m_Service;

        [SetUp]
        public void SetUp()
        {
            IMemoryService  memory    = ItemUses.Memory(ItemUses.POTIONS);
            IInventoryStore inventory = Inventories.Store(memory);
            FakeItemEffect  effect    = new FakeItemEffect(false, new[] { 0 }, 0);

            m_Service = ItemUses.Service(inventory, effect);
        }

        [Test]
        public void ThenTheMenuCannotUseIt()
        {
            Assert.That(m_Service.CanUseInMenu(ItemUses.Potion(ItemTarget.One, true)), Is.False);
        }
    }
}
