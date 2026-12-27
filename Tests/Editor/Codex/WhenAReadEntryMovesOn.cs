using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Store;
using UnityEngine;

namespace RPGFramework.Core.Tests.Codex
{
    /// <summary>The usual codex's quest read while Started, and then Failed.</summary>
    internal sealed class WhenAReadEntryMovesOn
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

            m_Memory.WriteByte(MemoryBank.Persistent, STATE, 1);
            m_Store.MarkRead(m_Quest);
            m_Memory.WriteByte(MemoryBank.Persistent, STATE, 3);
        }

        [TearDown]
        public void TearDown()
        {
            m_Database.Dispose();
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenItIsUnreadAgain()
        {
            Assert.IsTrue(m_Store.IsUnread(m_Quest));
        }

        [Test]
        public void ThenReadingItOnceMoreIsEnough()
        {
            m_Store.MarkRead(m_Quest);

            Assert.IsFalse(m_Store.IsUnread(m_Quest));
        }
    }
}
