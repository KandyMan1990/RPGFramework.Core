using NUnit.Framework;

namespace RPGFramework.Core.Tests.Equipment
{
    /// <summary>
    /// The Hero putting on one of the two Chain mails over the Leather with the equipment inventory full: the Chain's slot
    /// keeps the other, so the Leather has nowhere to go.
    /// </summary>
    internal sealed class WhenWhatComesOffHasNoRoom
    {
        private EquipmentGame m_Game;
        private bool          m_Equipped;

        [SetUp]
        public void SetUp()
        {
            m_Game     = new EquipmentGame(true);
            m_Equipped = m_Game.Service.Equip(m_Game.Database, EquipmentGame.HERO_RECORD, EquipmentGame.BODY, EquipmentGame.CHAIN);
        }

        [Test]
        public void ThenItIsRefused()
        {
            Assert.That(m_Equipped, Is.False);
        }

        [Test]
        public void ThenNothingMoves()
        {
            Assert.That(m_Game.Equipment.GetEquipped(EquipmentGame.HERO_RECORD, EquipmentGame.BODY), Is.EqualTo(EquipmentGame.LEATHER));
            Assert.That(m_Game.Inventory.GetItemCount(EquipmentGame.CHAIN), Is.EqualTo(2));
        }

        [Test]
        public void ThenNoOneIsRefreshed()
        {
            Assert.That(m_Game.Provider.Refreshed, Is.Empty);
        }
    }
}
