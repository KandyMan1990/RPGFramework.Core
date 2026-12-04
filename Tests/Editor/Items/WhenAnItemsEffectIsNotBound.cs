using System.Text.RegularExpressions;
using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Store;
using UnityEngine;
using UnityEngine.TestTools;

namespace RPGFramework.Core.Tests.Items
{
    /// <summary>A Potion whose effect the game has no code for: the effect database is Core's, holding none.</summary>
    internal sealed class WhenAnItemsEffectIsNotBound
    {
        private IInventoryStore m_Inventory;
        private IItemUseService m_Service;
        private ItemDefinition  m_Potion;

        [SetUp]
        public void SetUp()
        {
            IMemoryService memory = ItemUses.Memory(ItemUses.POTIONS);

            m_Inventory = Inventories.Store(memory);
            m_Service   = new ItemUseService(new NullItemEffectDatabase(), m_Inventory);
            m_Potion    = ItemUses.Potion(ItemTarget.One, true);
        }

        [Test]
        public void ThenTheEffectIsLogged()
        {
            LogAssert.Expect(LogType.Warning, new Regex("has no code in the game's IItemEffectDatabase"));

            m_Service.CanUseInMenu(m_Potion);
        }

        [Test]
        public void ThenTheMenuCannotUseIt()
        {
            Assert.That(m_Service.CanUseInMenu(m_Potion), Is.False);
        }

        [Test]
        public void ThenItChangesNoOne()
        {
            Assert.That(m_Service.Changes(m_Potion, 0), Is.False);
        }

        [Test]
        public void ThenUsingItDoesNothing()
        {
            ItemUseResult result = m_Service.Use(m_Potion, new[] { 0 });

            Assert.That(result.Used, Is.False);
            Assert.That(m_Inventory.GetItemCount(Inventories.POTION), Is.EqualTo(ItemUses.POTIONS));
        }
    }
}
