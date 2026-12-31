using NUnit.Framework;

namespace RPGFramework.Core.Tests.Equipment
{
    /// <summary>
    /// A script taking off all the Hero wears, a Bronze sword in the slot that must hold something and Leather in the one
    /// that need not, before they have joined.
    /// </summary>
    internal sealed class WhenEverythingIsTakenOff
    {
        private EquipmentGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new EquipmentGame(false);
            m_Game.Inventory.AddItem(EquipmentGame.STAFF, -1);

            m_Game.Service.TakeOffEverything(EquipmentGame.HERO_RECORD);
        }

        [Test]
        public void ThenASlotThatMayBeEmptyIsEmptied()
        {
            Assert.That(m_Game.Equipment.GetEquipped(EquipmentGame.HERO_RECORD, EquipmentGame.BODY), Is.Zero);
        }

        [Test]
        public void ThenASlotThatMustHoldSomethingIsEmptiedToo()
        {
            Assert.That(m_Game.Equipment.GetEquipped(EquipmentGame.HERO_RECORD, EquipmentGame.WEAPON), Is.Zero);
        }

        [Test]
        public void ThenItIsAllCarried()
        {
            Assert.That(m_Game.Inventory.GetItemCount(EquipmentGame.BRONZE),  Is.EqualTo(1));
            Assert.That(m_Game.Inventory.GetItemCount(EquipmentGame.LEATHER), Is.EqualTo(1));
        }

        [Test]
        public void ThenTheMemberIsRefreshedOnce()
        {
            Assert.That(m_Game.Provider.Refreshed, Is.EqualTo(new[] { EquipmentGame.HERO_RECORD }));
        }

        [Test]
        public void ThenNothingIsLeftOfWhatItGave()
        {
            Assert.That(m_Game.HeroPower, Is.Zero);
        }

        [Test]
        public void ThenAgainChangesNothing()
        {
            m_Game.Provider.ClearCalls();

            m_Game.Service.TakeOffEverything(EquipmentGame.HERO_RECORD);

            Assert.That(m_Game.Inventory.GetItemCount(EquipmentGame.BRONZE), Is.EqualTo(1));
            Assert.That(m_Game.Provider.Refreshed,                           Is.Empty);
        }
    }
}
