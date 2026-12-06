using NUnit.Framework;

namespace RPGFramework.Core.Tests.Equipment
{
    /// <summary>The Hero optimised where the Iron sword gives what the Bronze does and the Chain mail what the Leather does.</summary>
    internal sealed class WhenTheMemberIsOptimisedAmongEquals
    {
        private EquipmentGame m_Game;
        private bool          m_Changed;

        [SetUp]
        public void SetUp()
        {
            m_Game = new EquipmentGame(false);
            m_Game.Provider.SetPower(EquipmentGame.IRON, 4);
            m_Game.Provider.SetPower(EquipmentGame.CHAIN, 3);

            m_Changed = m_Game.Optimiser.Optimise(m_Game.Database, EquipmentGame.HERO_RECORD);
        }

        [Test]
        public void ThenATieKeepsWhatIsWorn()
        {
            Assert.That(m_Game.Equipment.GetEquipped(EquipmentGame.HERO_RECORD, EquipmentGame.WEAPON), Is.EqualTo(EquipmentGame.BRONZE));
            Assert.That(m_Game.Equipment.GetEquipped(EquipmentGame.HERO_RECORD, EquipmentGame.BODY), Is.EqualTo(EquipmentGame.LEATHER));
        }

        [Test]
        public void ThenItSaysNothingChanged()
        {
            Assert.That(m_Changed, Is.False);
        }
    }
}
