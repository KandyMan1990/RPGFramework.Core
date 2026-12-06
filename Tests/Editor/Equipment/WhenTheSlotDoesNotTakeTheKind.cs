using NUnit.Framework;

namespace RPGFramework.Core.Tests.Equipment
{
    /// <summary>The Hero asking to wear the Iron sword in the Body slot, which takes mail.</summary>
    internal sealed class WhenTheSlotDoesNotTakeTheKind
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
            Assert.That(m_Game.Service.CanEquip(m_Game.Database, EquipmentGame.HERO_RECORD, EquipmentGame.BODY, EquipmentGame.IRON), Is.False);
        }
    }
}
