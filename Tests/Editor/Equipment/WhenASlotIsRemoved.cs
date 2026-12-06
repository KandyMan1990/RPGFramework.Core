using NUnit.Framework;

namespace RPGFramework.Core.Tests.Equipment
{
    /// <summary>The Hero taking off the Leather, the Body slot allowing nothing, with a slot of the inventory empty.</summary>
    internal sealed class WhenASlotIsRemoved
    {
        private EquipmentGame m_Game;
        private bool          m_Removed;

        [SetUp]
        public void SetUp()
        {
            m_Game    = new EquipmentGame(false);
            m_Removed = m_Game.Service.Remove(m_Game.Database, EquipmentGame.HERO_RECORD, EquipmentGame.BODY);
        }

        [Test]
        public void ThenItSaysSo()
        {
            Assert.That(m_Removed, Is.True);
        }

        [Test]
        public void ThenItEmpties()
        {
            Assert.That(m_Game.Equipment.GetEquipped(EquipmentGame.HERO_RECORD, EquipmentGame.BODY), Is.Zero);
        }

        [Test]
        public void ThenItGoesBack()
        {
            Assert.That(m_Game.Inventory.GetItemCount(EquipmentGame.LEATHER), Is.EqualTo(1));
        }

        [Test]
        public void ThenTheMemberIsRefreshed()
        {
            Assert.That(m_Game.HeroPower, Is.EqualTo(4));
        }
    }
}
