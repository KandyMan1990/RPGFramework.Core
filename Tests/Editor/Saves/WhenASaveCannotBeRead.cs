using System;
using NUnit.Framework;
using RPGFramework.Core.SaveData;

namespace RPGFramework.Core.Tests.Saves
{
    /// <summary>
    /// Two saves of 300 and 750 gold, the player now holding 900, and the second one held by something else, so it cannot be
    /// read.
    /// </summary>
    internal sealed class WhenASaveCannotBeRead
    {
        private const string UNREADABLE = "save001.sav";

        private PlaythroughWithAutosaves m_Playthrough;

        [SetUp]
        public void SetUp()
        {
            m_Playthrough = new PlaythroughWithAutosaves(0);

            m_Playthrough.Gold = 750;
            m_Playthrough.Saves.TryCommitSave(UNREADABLE);
            m_Playthrough.Saves.TryCommitSave(SaveFiles.FILE_NAME);

            m_Playthrough.Gold               = 900;
            m_Playthrough.Storage.Unreadable = UNREADABLE;
        }

        [Test]
        public void ThenItIsShownAsDamaged()
        {
            SavePreview preview = m_Playthrough.Saves.ReadPreview(UNREADABLE);

            Assert.IsTrue(preview.IsDamaged);
            Assert.IsFalse(preview.CanLoad);
        }

        [Test]
        public void ThenTheOtherIsAsItWas()
        {
            Assert.IsTrue(m_Playthrough.Saves.ReadPreview(SaveFiles.FILE_NAME).CanLoad);
            Assert.AreEqual(750, m_Playthrough.GoldIn(SaveFiles.FILE_NAME));
        }

        [Test]
        public void ThenBeginningItLeavesThePlaythroughAsItIs()
        {
            Assert.Throws<InvalidOperationException>(() => m_Playthrough.Saves.BeginSave(UNREADABLE));

            Assert.AreEqual(900, m_Playthrough.Gold);
            Assert.AreEqual(SaveFiles.FILE_NAME, m_Playthrough.Saves.GetCurrentSaveFileName());
        }

        [Test]
        public void ThenItCanBeLoadedOnceItIsLetGo()
        {
            m_Playthrough.Storage.Unreadable = null;

            m_Playthrough.Saves.BeginSave(UNREADABLE);

            Assert.AreEqual(750, m_Playthrough.Gold);
        }
    }
}
