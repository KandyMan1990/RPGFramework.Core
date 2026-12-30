using System;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using RPGFramework.Core.SaveData;
using UnityEngine;
using UnityEngine.TestTools;

namespace RPGFramework.Core.Tests.Saves
{
    /// <summary>
    /// The disk itself, in a temporary folder: a file written, then written over with a folder standing where its temporary
    /// file goes, which every system refuses.
    /// </summary>
    internal sealed class WhenTheDiskRefusesAWrite
    {
        private const string OTHER_FILE = "save001.sav";

        private static readonly Regex m_Refused = new Regex("UnauthorizedAccessException|IOException");

        private string       m_Folder;
        private string       m_InTheWay;
        private ISaveStorage m_Storage;

        [SetUp]
        public void SetUp()
        {
            m_Folder   = Path.Combine(Path.GetTempPath(), "RPGFramework.Core.Tests." + Guid.NewGuid().ToString("N"));
            m_InTheWay = Path.Combine(m_Folder, SaveFiles.FILE_NAME + ".tmp");
            m_Storage  = new FileSaveStorage(m_Folder);

            Directory.CreateDirectory(m_Folder);

            m_Storage.TryWrite(SaveFiles.FILE_NAME, new byte[] { 1, 2, 3 });

            Directory.CreateDirectory(m_InTheWay);
        }

        [TearDown]
        public void TearDown()
        {
            Directory.Delete(m_Folder, true);
        }

        [Test]
        public void ThenItSaysSoAndTheFileIsAsItWas()
        {
            WriteRefused();

            Assert.IsTrue(m_Storage.TryRead(SaveFiles.FILE_NAME, out byte[] bytes));
            CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, bytes);
        }

        [Test]
        public void ThenTheNextIsWrittenOnceTheWayIsClear()
        {
            WriteRefused();
            Directory.Delete(m_InTheWay);

            Assert.IsTrue(m_Storage.TryWrite(SaveFiles.FILE_NAME, new byte[] { 4, 5 }));

            m_Storage.TryRead(SaveFiles.FILE_NAME, out byte[] bytes);

            CollectionAssert.AreEqual(new byte[] { 4, 5 }, bytes);
            CollectionAssert.AreEqual(new[] { SaveFiles.FILE_NAME }, m_Storage.GetFileNames());
        }

        [Test]
        public void ThenATemporaryFileAlreadyWrittenIsDeleted()
        {
            Directory.CreateDirectory(Path.Combine(m_Folder, OTHER_FILE));

            LogAssert.Expect(LogType.Exception, m_Refused);

            Assert.IsFalse(m_Storage.TryWrite(OTHER_FILE, new byte[] { 4, 5 }));
            CollectionAssert.AreEqual(new[] { SaveFiles.FILE_NAME }, m_Storage.GetFileNames());
        }

        [Test]
        public void ThenAMistakeOfOursIsStillThrown()
        {
            Assert.Throws<NullReferenceException>(() => m_Storage.TryWrite(OTHER_FILE, null));
        }

        // Logged twice: the write, then the temporary file's delete, as what stands there is a folder.
        private void WriteRefused()
        {
            LogAssert.Expect(LogType.Exception, m_Refused);
            LogAssert.Expect(LogType.Exception, m_Refused);

            Assert.IsFalse(m_Storage.TryWrite(SaveFiles.FILE_NAME, new byte[] { 4, 5 }));
        }
    }
}
