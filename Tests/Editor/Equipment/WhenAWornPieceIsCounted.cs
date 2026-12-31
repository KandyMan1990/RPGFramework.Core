using NUnit.Framework;

namespace RPGFramework.Core.Tests.Equipment
{
    /// <summary>The Hero and the Mage each wearing a Bronze sword, neither in the party, and one of them carried.</summary>
    internal sealed class WhenAWornPieceIsCounted
    {
        private EquipmentGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new EquipmentGame(false);
            m_Game.Equipment.SetEquipped(EquipmentGame.MAGE_RECORD, EquipmentGame.WEAPON, EquipmentGame.BRONZE);
            m_Game.Inventory.AddItem(EquipmentGame.BRONZE, 1);
        }

        [Test]
        public void ThenEveryoneWhoHasJoinedCountsOnce()
        {
            m_Game.Join(EquipmentGame.HERO_RECORD);
            m_Game.Join(EquipmentGame.MAGE_RECORD);

            Assert.That(m_Game.Service.CountWorn(EquipmentGame.BRONZE), Is.EqualTo(2));
        }

        [Test]
        public void ThenSomeoneWhoHasNotJoinedIsLeftOut()
        {
            m_Game.Join(EquipmentGame.MAGE_RECORD);

            Assert.That(m_Game.Service.CountWorn(EquipmentGame.BRONZE), Is.EqualTo(1));
        }

        [Test]
        public void ThenOneNoOneWearsIsNone()
        {
            m_Game.Join(EquipmentGame.HERO_RECORD);

            Assert.That(m_Game.Service.CountWorn(EquipmentGame.IRON), Is.Zero);
        }
    }
}
