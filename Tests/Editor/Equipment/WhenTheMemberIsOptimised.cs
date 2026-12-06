using NUnit.Framework;

namespace RPGFramework.Core.Tests.Equipment
{
    /// <summary>
    /// The Hero optimised by Core's optimiser: the Iron sword gives more than the Bronze, the Staff more still but is the
    /// Mage's, and the Chain mail more than the Leather or nothing.
    /// </summary>
    internal sealed class WhenTheMemberIsOptimised
    {
        private EquipmentGame m_Game;
        private bool          m_Changed;

        [SetUp]
        public void SetUp()
        {
            m_Game    = new EquipmentGame(false);
            m_Changed = m_Game.Optimiser.Optimise(m_Game.Database, EquipmentGame.HERO_RECORD);
        }

        [Test]
        public void ThenItSaysSo()
        {
            Assert.That(m_Changed, Is.True);
        }

        [Test]
        public void ThenEachSlotHoldsWhatRatesHighest()
        {
            Assert.That(m_Game.Equipment.GetEquipped(EquipmentGame.HERO_RECORD, EquipmentGame.WEAPON), Is.EqualTo(EquipmentGame.IRON));
            Assert.That(m_Game.Equipment.GetEquipped(EquipmentGame.HERO_RECORD, EquipmentGame.BODY), Is.EqualTo(EquipmentGame.CHAIN));
        }

        [Test]
        public void ThenWhatCameOffIsInTheInventory()
        {
            Assert.That(m_Game.Inventory.GetItemCount(EquipmentGame.BRONZE), Is.EqualTo(1));
            Assert.That(m_Game.Inventory.GetItemCount(EquipmentGame.LEATHER), Is.EqualTo(1));
        }

        [Test]
        public void ThenTheMemberIsLeftRefreshed()
        {
            Assert.That(m_Game.HeroPower, Is.EqualTo(9 + 7));
        }
    }
}
