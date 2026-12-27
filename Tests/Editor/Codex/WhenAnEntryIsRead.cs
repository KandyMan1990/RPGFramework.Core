using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Store;
using UnityEngine;

namespace RPGFramework.Core.Tests.Codex
{
    /// <summary>The usual codex's quest found and then read, its state 1.</summary>
    internal sealed class WhenAnEntryIsRead
    {
        private const ushort STATE = CodexAuthoring.QUESTS_OFFSET;

        private IMemoryService       m_Memory;
        private CodexDatabaseAsset   m_Asset;
        private ICodexDatabase       m_Database;
        private ICodexStateStore     m_Store;
        private CodexEntryDefinition m_Quest;

        [SetUp]
        public void SetUp()
        {
            m_Memory   = TestMemory.Make(64);
            m_Asset    = CodexAuthoring.KeepingWhatIsRead();
            m_Database = CodexAuthoring.Exported(m_Asset);
            m_Store    = new CodexStateStore(m_Memory, CodexAuthoring.Map());
            m_Quest    = CodexAuthoring.Entry(m_Database, CodexAuthoring.OLD_LETTER);

            m_Store.Raise(m_Quest, 1);
            m_Store.MarkRead(m_Quest);
        }

        [TearDown]
        public void TearDown()
        {
            m_Database.Dispose();
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenItIsNoLongerUnread()
        {
            Assert.IsFalse(m_Store.IsUnread(m_Quest));
        }

        [Test]
        public void ThenItKeepsItsState()
        {
            Assert.AreEqual(1, m_Memory.ReadByte(MemoryBank.Persistent, STATE));
        }

        [Test]
        public void ThenTheStateItWasReadInIsKept()
        {
            Assert.AreEqual(1, m_Memory.ReadByte(MemoryBank.Persistent, CodexAuthoring.READ_OFFSET));
        }
    }
}
