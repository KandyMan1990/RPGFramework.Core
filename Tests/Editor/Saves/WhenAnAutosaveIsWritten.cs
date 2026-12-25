using NUnit.Framework;

namespace RPGFramework.Core.Tests.Saves
{
    internal sealed class WhenAnAutosaveIsWritten
    {
        private const string AUTOSAVE = "autosave000.sav";

        private PlaythroughWithAutosaves m_Playthrough;

        [SetUp]
        public void SetUp()
        {
            m_Playthrough = new PlaythroughWithAutosaves(3);

            m_Playthrough.AutosaveWith(750);
        }

        [Test]
        public void ThenItHoldsThePlaythroughAsItIs()
        {
            Assert.AreEqual(750, m_Playthrough.GoldIn(AUTOSAVE));
        }

        [Test]
        public void ThenThePlayersOwnSaveIsLeftAsItWas()
        {
            Assert.AreEqual(PlaythroughWithAutosaves.SAVED_GOLD, m_Playthrough.GoldIn(SaveFiles.FILE_NAME));
        }

        [Test]
        public void ThenTheCurrentSaveIsStillThePlayers()
        {
            Assert.AreEqual(SaveFiles.FILE_NAME, m_Playthrough.Saves.GetCurrentSaveFileName());
        }

        [Test]
        public void ThenItIsListedBesideThePlayersSave()
        {
            CollectionAssert.AreEquivalent(new[] { SaveFiles.FILE_NAME, AUTOSAVE }, m_Playthrough.Saves.GetListOfSaveFiles());
        }

        [Test]
        public void ThenOnlyItIsAnAutosave()
        {
            Assert.IsTrue(m_Playthrough.Saves.ReadPreview(AUTOSAVE).IsAutosave);
            Assert.IsFalse(m_Playthrough.Saves.ReadPreview(SaveFiles.FILE_NAME).IsAutosave);
        }

        [Test]
        public void ThenItLoadsAsAnySaveDoes()
        {
            m_Playthrough.Saves.BeginSave(SaveFiles.FILE_NAME);
            m_Playthrough.Saves.BeginSave(AUTOSAVE);

            Assert.AreEqual(750, m_Playthrough.Gold);
            Assert.IsTrue(m_Playthrough.LoadedFromSave);
        }
    }
}
