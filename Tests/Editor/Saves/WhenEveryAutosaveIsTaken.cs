using NUnit.Framework;

namespace RPGFramework.Core.Tests.Saves
{
    /// <summary>Three autosaves written in a game that keeps three, holding 1, 2 and 3 gold.</summary>
    internal sealed class WhenEveryAutosaveIsTaken
    {
        private PlaythroughWithAutosaves m_Playthrough;

        [SetUp]
        public void SetUp()
        {
            m_Playthrough = new PlaythroughWithAutosaves(3);

            m_Playthrough.AutosaveWith(1);
            m_Playthrough.AutosaveWith(2);
            m_Playthrough.AutosaveWith(3);
        }

        [Test]
        public void ThenEachHasAFileOfItsOwn()
        {
            AssertAutosavesHold(1, 2, 3);
        }

        [Test]
        public void ThenTheOldestIsWrittenOver()
        {
            m_Playthrough.AutosaveWith(4);

            AssertAutosavesHold(4, 2, 3);
        }

        [Test]
        public void ThenTheNextOldestIsWrittenOverAfterIt()
        {
            m_Playthrough.AutosaveWith(4);
            m_Playthrough.AutosaveWith(5);

            AssertAutosavesHold(4, 5, 3);
        }

        [Test]
        public void ThenOneThePlayerDeletedIsWrittenFirst()
        {
            m_Playthrough.Saves.TryDeleteSave("autosave002.sav");
            m_Playthrough.AutosaveWith(4);

            AssertAutosavesHold(1, 2, 4);
        }

        [Test]
        public void ThenNoOtherFileIsWritten()
        {
            m_Playthrough.AutosaveWith(4);

            Assert.AreEqual(4, m_Playthrough.Storage.Count);
            Assert.AreEqual(PlaythroughWithAutosaves.SAVED_GOLD, m_Playthrough.GoldIn(SaveFiles.FILE_NAME));
        }

        private void AssertAutosavesHold(uint first, uint second, uint third)
        {
            Assert.AreEqual(first, m_Playthrough.GoldIn("autosave000.sav"));
            Assert.AreEqual(second, m_Playthrough.GoldIn("autosave001.sav"));
            Assert.AreEqual(third, m_Playthrough.GoldIn("autosave002.sav"));
        }
    }
}
