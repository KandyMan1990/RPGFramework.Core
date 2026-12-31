using NUnit.Framework;

namespace RPGFramework.Core.Tests.Equipment
{
    /// <summary>
    /// A script taking Bronze swords away: one carried, one worn by the Hero and one by the Mage, both joined, in the slot
    /// that must hold something.
    /// </summary>
    internal sealed class WhenAPieceIsTakenAway
    {
        private EquipmentGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new EquipmentGame(false);
            m_Game.Equipment.SetEquipped(EquipmentGame.MAGE_RECORD, EquipmentGame.WEAPON, EquipmentGame.BRONZE);
            m_Game.Inventory.AddItem(EquipmentGame.BRONZE, 1);
            m_Game.Join(EquipmentGame.HERO_RECORD);
            m_Game.Join(EquipmentGame.MAGE_RECORD);
        }

        [Test]
        public void ThenTheOneCarriedGoesFirst()
        {
            m_Game.Service.TakeAway(EquipmentGame.BRONZE, 1);

            Assert.That(m_Game.Inventory.GetItemCount(EquipmentGame.BRONZE), Is.Zero);
            Assert.That(m_Game.Service.CountWorn(EquipmentGame.BRONZE),      Is.EqualTo(2));
        }

        [Test]
        public void ThenNoOneIsRefreshedForTheOneCarried()
        {
            m_Game.Service.TakeAway(EquipmentGame.BRONZE, 1);

            Assert.That(m_Game.Provider.Refreshed, Is.Empty);
        }

        [Test]
        public void ThenTheNextComesOffTheFirstInTheRoster()
        {
            m_Game.Service.TakeAway(EquipmentGame.BRONZE, 2);

            Assert.That(m_Game.Equipment.GetEquipped(EquipmentGame.HERO_RECORD, EquipmentGame.WEAPON), Is.Zero);
            Assert.That(m_Game.Equipment.GetEquipped(EquipmentGame.MAGE_RECORD, EquipmentGame.WEAPON), Is.EqualTo(EquipmentGame.BRONZE));
        }

        [Test]
        public void ThenOnlyTheOneItCameOffIsRefreshed()
        {
            m_Game.Service.TakeAway(EquipmentGame.BRONZE, 2);

            Assert.That(m_Game.Provider.Refreshed, Is.EqualTo(new[] { EquipmentGame.HERO_RECORD }));
        }

        [Test]
        public void ThenWhatComesOffIsNotCarried()
        {
            m_Game.Service.TakeAway(EquipmentGame.BRONZE, 3);

            Assert.That(m_Game.Inventory.GetItemCount(EquipmentGame.BRONZE), Is.Zero);
        }

        [Test]
        public void ThenMoreThanThereAreTakesThemAll()
        {
            m_Game.Service.TakeAway(EquipmentGame.BRONZE, int.MaxValue);

            Assert.That(m_Game.Service.CountWorn(EquipmentGame.BRONZE), Is.Zero);
        }

        [Test]
        public void ThenWhatElseTheyWearStaysOn()
        {
            m_Game.Service.TakeAway(EquipmentGame.BRONZE, 3);

            Assert.That(m_Game.Equipment.GetEquipped(EquipmentGame.HERO_RECORD, EquipmentGame.BODY), Is.EqualTo(EquipmentGame.LEATHER));
        }
    }
}
