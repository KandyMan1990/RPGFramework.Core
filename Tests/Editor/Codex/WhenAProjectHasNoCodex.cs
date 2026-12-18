using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.Codex
{
    /// <summary>The codex a project with no Codex Database exports, read back as a player reads it.</summary>
    internal sealed class WhenAProjectHasNoCodex
    {
        private ICodexDatabase m_Database;

        [SetUp]
        public void SetUp()
        {
            byte[] file = CodexExport.WriteEmpty(new Databases.FakeIconEncoder(1));

            m_Database = CodexFile.Read(file);
        }

        [TearDown]
        public void TearDown()
        {
            m_Database.Dispose();
        }

        [Test]
        public void ThenItHoldsNoEntries()
        {
            Assert.That(m_Database.Entries, Is.Empty);
        }

        [Test]
        public void ThenItNamesNoSheets()
        {
            Assert.That(m_Database.SheetNames, Is.Empty);
        }
    }
}
