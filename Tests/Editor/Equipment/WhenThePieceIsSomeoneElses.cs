using NUnit.Framework;

namespace RPGFramework.Core.Tests.Equipment
{
    /// <summary>The Hero asking to wear the Staff, which only the Mage may, the provider allowing every piece.</summary>
    internal sealed class WhenThePieceIsSomeoneElses
    {
        private EquipmentGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new EquipmentGame(false);
        }

        [Test]
        public void ThenItIsRefused()
        {
            Assert.That(m_Game.Service.CanEquip(m_Game.Database, EquipmentGame.HERO_RECORD, EquipmentGame.WEAPON, EquipmentGame.STAFF), Is.False);
        }

        [Test]
        public void ThenTheMemberCannotWearIt()
        {
            Assert.That(m_Game.Service.CanWear(m_Game.Database, EquipmentGame.HERO_RECORD, EquipmentGame.WEAPON, EquipmentGame.STAFF), Is.False);
        }
    }
}
