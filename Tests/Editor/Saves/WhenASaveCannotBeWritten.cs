using NUnit.Framework;

namespace RPGFramework.Core.Tests.Saves
{
    /// <summary>
    /// A playthrough saved with 300 gold, then, the player holding 750, the disk refusing it: over the same file and in a new
    /// one.
    /// </summary>
    internal sealed class WhenASaveCannotBeWritten
    {
        private const string NEW_FILE = "save001.sav";

        private PlaythroughWithAutosaves m_Playthrough;
        private bool                     m_WrittenOver;
        private bool                     m_WrittenNew;

        [SetUp]
        public void SetUp()
        {
            m_Playthrough = new PlaythroughWithAutosaves(0);

            m_Playthrough.Gold                  = 750;
            m_Playthrough.Storage.RefusesWrites = true;

            m_WrittenOver = m_Playthrough.Saves.TryCommitSave(SaveFiles.FILE_NAME);
            m_WrittenNew  = m_Playthrough.Saves.TryCommitSave(NEW_FILE);
        }

        [Test]
        public void ThenTheCallerIsTold()
        {
            Assert.IsFalse(m_WrittenOver);
            Assert.IsFalse(m_WrittenNew);
        }

        [Test]
        public void ThenTheOldSaveIsKept()
        {
            Assert.AreEqual(PlaythroughWithAutosaves.SAVED_GOLD, m_Playthrough.GoldIn(SaveFiles.FILE_NAME));
        }

        [Test]
        public void ThenTheCurrentSaveIsStillTheOneBefore()
        {
            Assert.AreEqual(SaveFiles.FILE_NAME, m_Playthrough.Saves.GetCurrentSaveFileName());
        }

        [Test]
        public void ThenItIsWrittenOnceTheDiskTakesIt()
        {
            m_Playthrough.Storage.RefusesWrites = false;

            Assert.IsTrue(m_Playthrough.Saves.TryCommitSave(NEW_FILE));
            Assert.AreEqual(750, m_Playthrough.GoldIn(NEW_FILE));
            Assert.AreEqual(NEW_FILE, m_Playthrough.Saves.GetCurrentSaveFileName());
        }
    }
}
