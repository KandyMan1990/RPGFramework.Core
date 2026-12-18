using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Store;
using UnityEngine;

namespace RPGFramework.Core.Tests.Codex
{
    /// <summary>The usual codex's Slime raised, its state in element 3 of the Bestiary's array.</summary>
    internal sealed class WhenAnEntryIsRaised
    {
        private const ushort SLIME = CodexAuthoring.BESTIARY_OFFSET + CodexAuthoring.SLIME_ELEMENT;

        private IMemoryService       m_Memory;
        private CodexDatabaseAsset   m_Asset;
        private ICodexDatabase       m_Database;
        private ICodexStateStore     m_Store;
        private CodexEntryDefinition m_Slime;

        [SetUp]
        public void SetUp()
        {
            m_Memory   = TestMemory.Make(32);
            m_Asset    = CodexAuthoring.Usual();
            m_Database = CodexAuthoring.Exported(m_Asset);
            m_Store    = new CodexStateStore(m_Memory, CodexAuthoring.Map());
            m_Slime    = CodexAuthoring.Entry(m_Database, CodexAuthoring.SLIME);
        }

        [TearDown]
        public void TearDown()
        {
            m_Database.Dispose();
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenALowerStateRises()
        {
            m_Memory.WriteByte(MemoryBank.Persistent, SLIME, 1);

            m_Store.Raise(m_Slime, 2);

            Assert.That(m_Memory.ReadByte(MemoryBank.Persistent, SLIME), Is.EqualTo(2));
        }

        [Test]
        public void ThenAHigherStateStays()
        {
            m_Memory.WriteByte(MemoryBank.Persistent, SLIME, 2);

            m_Store.Raise(m_Slime, 1);

            Assert.That(m_Memory.ReadByte(MemoryBank.Persistent, SLIME), Is.EqualTo(2));
        }

        [Test]
        public void ThenNoOtherEntryChanges()
        {
            m_Store.Raise(m_Slime, 1);

            byte[] neighbours = { m_Memory.ReadByte(MemoryBank.Persistent, SLIME - 1), m_Memory.ReadByte(MemoryBank.Persistent, SLIME + 1) };

            Assert.That(neighbours, Is.EqualTo(new byte[] { 0, 0 }));
        }
    }
}
