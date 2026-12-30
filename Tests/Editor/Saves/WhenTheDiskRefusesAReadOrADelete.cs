using System;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using RPGFramework.Core.SaveData;
using UnityEngine;
using UnityEngine.TestTools;

namespace RPGFramework.Core.Tests.Saves
{
    /// <summary>The disk itself, in a temporary folder: a folder of a save's name, which cannot be read or deleted as a file.</summary>
    internal sealed class WhenTheDiskRefusesAReadOrADelete
    {
        private static readonly Regex m_Refused = new Regex("UnauthorizedAccessException|IOException");

        private string       m_Folder;
        private ISaveStorage m_Storage;

        [SetUp]
        public void SetUp()
        {
            m_Folder  = Path.Combine(Path.GetTempPath(), "RPGFramework.Core.Tests." + Guid.NewGuid().ToString("N"));
            m_Storage = new FileSaveStorage(m_Folder);

            Directory.CreateDirectory(Path.Combine(m_Folder, SaveFiles.FILE_NAME));
        }

        [TearDown]
        public void TearDown()
        {
            Directory.Delete(m_Folder, true);
        }

        [Test]
        public void ThenTheReadSaysSoAndIsLogged()
        {
            LogAssert.Expect(LogType.Exception, m_Refused);

            Assert.IsFalse(m_Storage.TryRead(SaveFiles.FILE_NAME, out byte[] bytes));
            Assert.IsNull(bytes);
        }

        [Test]
        public void ThenTheDeleteSaysSoAndIsLogged()
        {
            LogAssert.Expect(LogType.Exception, m_Refused);

            Assert.IsFalse(m_Storage.TryDelete(SaveFiles.FILE_NAME));
        }
    }
}
