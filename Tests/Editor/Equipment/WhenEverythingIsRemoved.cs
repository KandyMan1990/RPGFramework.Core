using NUnit.Framework;

namespace RPGFramework.Core.Tests.Equipment
{
    /// <summary>The Hero taking everything off, the Weapon slot having to hold something and the Body not.</summary>
    internal sealed class WhenEverythingIsRemoved
    {
        private EquipmentGame m_Game;
        private bool          m_CouldRemove;
        private bool          m_Removed;

        [SetUp]
        public void SetUp()
        {
            m_Game        = new EquipmentGame(false);
            m_CouldRemove = m_Game.Service.CanRemoveAll(m_Game.Database, EquipmentGame.HERO_RECORD);
            m_Removed     = m_Game.Service.RemoveAll(m_Game.Database, EquipmentGame.HERO_RECORD);
        }

        [Test]
        public void ThenItWasAllowed()
        {
            Assert.That(m_CouldRemove, Is.True);
        }

        [Test]
        public void ThenItSaysSo()
        {
            Assert.That(m_Removed, Is.True);
        }

        [Test]
        public void ThenEachRemovableSlotEmpties()
        {
            Assert.That(m_Game.Equipment.GetEquipped(EquipmentGame.HERO_RECORD, EquipmentGame.BODY), Is.Zero);
        }

        [Test]
        public void ThenASlotThatMustHoldSomethingKeepsIt()
        {
            Assert.That(m_Game.Equipment.GetEquipped(EquipmentGame.HERO_RECORD, EquipmentGame.WEAPON), Is.EqualTo(EquipmentGame.BRONZE));
        }

        [Test]
        public void ThenTheMemberIsRefreshedOnce()
        {
            Assert.That(m_Game.Provider.Refreshed, Is.EqualTo(new[] { EquipmentGame.HERO_RECORD }));
        }

        [Test]
        public void ThenNothingIsLeftToRemove()
        {
            Assert.That(m_Game.Service.CanRemoveAll(m_Game.Database, EquipmentGame.HERO_RECORD), Is.False);
        }
    }
}
