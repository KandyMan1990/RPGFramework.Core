using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Store;
using UnityEngine;

namespace RPGFramework.Core.Tests.Codex
{
    /// <summary>The usual codex's Slime, its state element 3 of the Bestiary's array, which holds 2.</summary>
    internal sealed class WhenAnEntrysStateIsRead
    {
        private CodexDatabaseAsset m_Asset;
        private ICodexDatabase     m_Database;
        private byte               m_State;

        [SetUp]
        public void SetUp()
        {
            IMemoryService memory = TestMemory.Make(32);

            memory.WriteByte(MemoryBank.Persistent, CodexAuthoring.BESTIARY_OFFSET + CodexAuthoring.SLIME_ELEMENT, 2);

            m_Asset    = CodexAuthoring.Usual();
            m_Database = CodexAuthoring.Exported(m_Asset);

            ICodexStateStore store = new CodexStateStore(memory, CodexAuthoring.Map());

            m_State = store.Read(CodexAuthoring.Entry(m_Database, CodexAuthoring.SLIME));
        }

        [TearDown]
        public void TearDown()
        {
            m_Database.Dispose();
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenItIsItsElementsValue()
        {
            Assert.That(m_State, Is.EqualTo(2));
        }
    }
}
