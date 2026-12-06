using NUnit.Framework;

namespace RPGFramework.Core.Tests.Equipment
{
    /// <summary>
    /// The Hero putting on the Iron sword, the last of it, over the Bronze, with the equipment inventory full: the Iron's
    /// slot, emptied, takes the Bronze.
    /// </summary>
    internal sealed class WhenAPieceIsEquipped
    {
        private EquipmentGame m_Game;
        private bool          m_Equipped;

        [SetUp]
        public void SetUp()
        {
            m_Game     = new EquipmentGame(true);
            m_Equipped = m_Game.Service.Equip(m_Game.Database, EquipmentGame.HERO_RECORD, EquipmentGame.WEAPON, EquipmentGame.IRON);
        }

        [Test]
        public void ThenItSaysSo()
        {
            Assert.That(m_Equipped, Is.True);
        }

        [Test]
        public void ThenTheSlotHoldsIt()
        {
            Assert.That(m_Game.Equipment.GetEquipped(EquipmentGame.HERO_RECORD, EquipmentGame.WEAPON), Is.EqualTo(EquipmentGame.IRON));
        }

        [Test]
        public void ThenOneLeavesTheInventory()
        {
            Assert.That(m_Game.Inventory.GetItemCount(EquipmentGame.IRON), Is.Zero);
        }

        [Test]
        public void ThenWhatCameOffGoesBack()
        {
            Assert.That(m_Game.Inventory.GetItemCount(EquipmentGame.BRONZE), Is.EqualTo(1));
        }

        [Test]
        public void ThenTheMemberIsRefreshed()
        {
            Assert.That(m_Game.HeroPower, Is.EqualTo(9 + 3));
        }
    }
}
