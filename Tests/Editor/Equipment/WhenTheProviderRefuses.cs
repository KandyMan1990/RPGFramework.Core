using NUnit.Framework;

namespace RPGFramework.Core.Tests.Equipment
{
    /// <summary>The Hero asking to wear the Iron sword, which the data allows and the game's provider refuses.</summary>
    internal sealed class WhenTheProviderRefuses
    {
        private EquipmentGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new EquipmentGame(false);
            m_Game.Provider.Refuse(EquipmentGame.IRON);
        }

        [Test]
        public void ThenItIsRefused()
        {
            Assert.That(m_Game.Service.CanEquip(m_Game.Database, EquipmentGame.HERO_RECORD, EquipmentGame.WEAPON, EquipmentGame.IRON), Is.False);
        }

        [Test]
        public void ThenTheMemberCannotWearIt()
        {
            Assert.That(m_Game.Service.CanWear(m_Game.Database, EquipmentGame.HERO_RECORD, EquipmentGame.WEAPON, EquipmentGame.IRON), Is.False);
        }
    }
}
