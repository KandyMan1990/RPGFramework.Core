using System;
using System.IO;
using NUnit.Framework;
using RPGFramework.Core.SaveData;

namespace RPGFramework.Core.Tests.Saves
{
    /// <summary>The disk itself: the folder Core keeps files in, here a temporary one.</summary>
    internal sealed class WhenAFileIsWrittenToTheSaveFolder
    {
        private string       m_Folder;
        private ISaveStorage m_Storage;

        [SetUp]
        public void SetUp()
        {
            m_Folder  = Path.Combine(Path.GetTempPath(), "RPGFramework.Core.Tests." + Guid.NewGuid().ToString("N"));
            m_Storage = new FileSaveStorage(m_Folder);

            Directory.CreateDirectory(m_Folder);

            m_Storage.TryWrite(SaveFiles.FILE_NAME, new byte[] { 1, 2, 3 });
            m_Storage.TryWrite(SaveFiles.FILE_NAME, new byte[] { 4, 5 });
        }

        [TearDown]
        public void TearDown()
        {
            Directory.Delete(m_Folder, true);
        }

        [Test]
        public void ThenItReadsBackAsLastWritten()
        {
            Assert.IsTrue(m_Storage.TryRead(SaveFiles.FILE_NAME, out byte[] bytes));
            CollectionAssert.AreEqual(new byte[] { 4, 5 }, bytes);
        }

        [Test]
        public void ThenWritingOverItLeavesNoOtherFile()
        {
            CollectionAssert.AreEqual(new[] { SaveFiles.FILE_NAME }, m_Storage.GetFileNames());
        }

        [Test]
        public void ThenItExistsUntilItIsDeleted()
        {
            Assert.IsTrue(m_Storage.Exists(SaveFiles.FILE_NAME));

            Assert.IsTrue(m_Storage.TryDelete(SaveFiles.FILE_NAME));

            Assert.IsFalse(m_Storage.Exists(SaveFiles.FILE_NAME));
        }
    }
}
