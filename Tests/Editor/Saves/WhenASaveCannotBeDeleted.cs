using NUnit.Framework;

namespace RPGFramework.Core.Tests.Saves
{
    internal sealed class WhenASaveCannotBeDeleted
    {
        private PlaythroughWithAutosaves m_Playthrough;
        private bool                     m_Deleted;

        [SetUp]
        public void SetUp()
        {
            m_Playthrough = new PlaythroughWithAutosaves(0);

            m_Playthrough.Storage.RefusesDeletes = true;

            m_Deleted = m_Playthrough.Saves.TryDeleteSave(SaveFiles.FILE_NAME);
        }

        [Test]
        public void ThenTheCallerIsTold()
        {
            Assert.IsFalse(m_Deleted);
        }

        [Test]
        public void ThenItIsKept()
        {
            Assert.AreEqual(PlaythroughWithAutosaves.SAVED_GOLD, m_Playthrough.GoldIn(SaveFiles.FILE_NAME));
        }

        [Test]
        public void ThenItIsDeletedOnceTheDiskAllowsIt()
        {
            m_Playthrough.Storage.RefusesDeletes = false;

            Assert.IsTrue(m_Playthrough.Saves.TryDeleteSave(SaveFiles.FILE_NAME));
            Assert.IsFalse(m_Playthrough.Has(SaveFiles.FILE_NAME));
        }
    }
}
