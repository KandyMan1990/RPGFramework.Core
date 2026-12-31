using NUnit.Framework;

namespace RPGFramework.Core.Tests.Equipment
{
    /// <summary>
    /// A script taking off all the Hero wears with every inventory slot holding something else: the Bronze sword has
    /// nowhere to go, and the Chain mail stacks on those carried.
    /// </summary>
    internal sealed class WhenEverythingIsTakenOffWithNoRoom
    {
        private EquipmentGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new EquipmentGame(true);
            m_Game.Equipment.SetEquipped(EquipmentGame.HERO_RECORD, EquipmentGame.BODY, EquipmentGame.CHAIN);

            m_Game.Service.TakeOffEverything(EquipmentGame.HERO_RECORD);
        }

        [Test]
        public void ThenAPieceWithNoRoomStaysOn()
        {
            Assert.That(m_Game.Equipment.GetEquipped(EquipmentGame.HERO_RECORD, EquipmentGame.WEAPON), Is.EqualTo(EquipmentGame.BRONZE));
        }

        [Test]
        public void ThenTheRestComesOff()
        {
            Assert.That(m_Game.Equipment.GetEquipped(EquipmentGame.HERO_RECORD, EquipmentGame.BODY), Is.Zero);
            Assert.That(m_Game.Inventory.GetItemCount(EquipmentGame.CHAIN),                          Is.EqualTo(3));
        }
    }
}
