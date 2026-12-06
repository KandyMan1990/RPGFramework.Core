using NUnit.Framework;

namespace RPGFramework.Core.Tests.Equipment
{
    /// <summary>The Hero taking off the Bronze sword, though the Weapon slot must hold something.</summary>
    internal sealed class WhenASlotThatMustHoldSomethingIsRemoved
    {
        private EquipmentGame m_Game;
        private bool          m_Removed;

        [SetUp]
        public void SetUp()
        {
            m_Game    = new EquipmentGame(false);
            m_Removed = m_Game.Service.Remove(m_Game.Database, EquipmentGame.HERO_RECORD, EquipmentGame.WEAPON);
        }

        [Test]
        public void ThenItIsRefused()
        {
            Assert.That(m_Removed, Is.False);
        }

        [Test]
        public void ThenItStaysOn()
        {
            Assert.That(m_Game.Equipment.GetEquipped(EquipmentGame.HERO_RECORD, EquipmentGame.WEAPON), Is.EqualTo(EquipmentGame.BRONZE));
        }
    }
}
