using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.SharedTypes;

namespace RPGFramework.Core.Tests.Equipment
{
    /// <summary>The Iron sword previewed in the Hero's Weapon slot, over the Bronze.</summary>
    internal sealed class WhenAChangeIsPreviewed
    {
        private EquipmentGame m_Game;
        private byte[]        m_PersistentBefore;
        private byte[]        m_SessionBefore;
        private SavePreview   m_Preview;

        [SetUp]
        public void SetUp()
        {
            m_Game             = new EquipmentGame(false);
            m_PersistentBefore = m_Game.Banks.Copy(MemoryBank.Persistent);
            m_SessionBefore    = m_Game.Banks.Copy(MemoryBank.Session);
            m_Preview          = m_Game.Service.Preview(EquipmentGame.HERO_RECORD, EquipmentGame.WEAPON, EquipmentGame.IRON);
        }

        [Test]
        public void ThenThePreviewHoldsTheRefreshedNumbers()
        {
            string power = VariablePath.Field(CoreVariables.ROSTER, EquipmentGame.HERO_RECORD, EquipmentGame.POWER);

            Assert.That(m_Preview.Read<ushort>(power), Is.EqualTo(9 + 3));
        }

        [Test]
        public void ThenTheBanksAreAsTheyWere()
        {
            Assert.That(m_Game.Banks.Copy(MemoryBank.Persistent), Is.EqualTo(m_PersistentBefore));
            Assert.That(m_Game.Banks.Copy(MemoryBank.Session), Is.EqualTo(m_SessionBefore));
        }
    }
}
