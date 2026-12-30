using NUnit.Framework;
using RPGFramework.Core.SharedTypes;

namespace RPGFramework.Core.Tests.Saves
{
    /// <summary>A playthrough put aside for a made-up save, five seconds passing since.</summary>
    internal sealed class WhenAPlaythroughIsPutAside
    {
        private PlaythroughWithClocks m_Playthrough;

        [SetUp]
        public void SetUp()
        {
            m_Playthrough = new PlaythroughWithClocks();

            m_Playthrough.Aside.PutAside(m_Playthrough.MadeUpSave());
            m_Playthrough.Pass(5f);
        }

        [TearDown]
        public void TearDown()
        {
            m_Playthrough.Close();
        }

        [Test]
        public void ThenTheMadeUpSavesValuesAreInItsPlace()
        {
            Assert.AreEqual(PlaythroughWithClocks.MADE_UP_GOLD, m_Playthrough.Gold);
        }

        [Test]
        public void ThenWhatHappenedThisSessionIsForgotten()
        {
            Assert.IsFalse(m_Playthrough.Heard);
        }

        [Test]
        public void ThenItIsNotLoadedFromASave()
        {
            Assert.IsFalse(m_Playthrough.Memory.ReadBool(MemoryBank.Session, 0));
        }

        [Test]
        public void ThenThePlayersSettingsAreKept()
        {
            Assert.AreEqual(PlaythroughWithClocks.SETTING, m_Playthrough.Setting);
        }

        [Test]
        public void ThenThePlayTimeIsHeld()
        {
            Assert.AreEqual(PlaythroughWithClocks.MADE_UP_TIME, m_Playthrough.PlayTime.PlayTime);
        }

        [Test]
        public void ThenTheCurrentSaveIsStillThePlaythroughs()
        {
            Assert.AreEqual(SaveFiles.FILE_NAME, m_Playthrough.Saves.GetCurrentSaveFileName());
        }

        [Test]
        public void ThenNothingIsWritten()
        {
            Assert.AreEqual(1, m_Playthrough.Storage.Writes);
        }
    }
}
