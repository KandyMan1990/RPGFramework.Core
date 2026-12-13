using NUnit.Framework;

namespace RPGFramework.Core.Tests.Equipment
{
    /// <summary>The Copper sword, which anyone may wear, with none in the equipment inventory, as a shop would show it.</summary>
    internal sealed class WhenAPieceIsNotCarried
    {
        private EquipmentGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new EquipmentGame(false);
        }

        [Test]
        public void ThenAMemberItSuitsCanWearIt()
        {
            Assert.That(m_Game.Service.CanWear(m_Game.Database, EquipmentGame.HERO_RECORD, EquipmentGame.WEAPON, EquipmentGame.COPPER), Is.True);
        }

        [Test]
        public void ThenItCannotBeEquipped()
        {
            Assert.That(m_Game.Service.CanEquip(m_Game.Database, EquipmentGame.HERO_RECORD, EquipmentGame.WEAPON, EquipmentGame.COPPER), Is.False);
        }
    }
}
