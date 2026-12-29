using ItemAuthoring = RPGFramework.Core.Tests.Databases.ItemAuthoring;
using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Tooling;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Core.Tests.Codex
{
    /// <summary>The usual codex exported and read back as a player reads it, the Slime given a picture.</summary>
    internal sealed class WhenACodexIsExported
    {
        private Sprite             m_Picture;
        private CodexDatabaseAsset m_Asset;
        private ICodexDatabase     m_Database;

        [SetUp]
        public void SetUp()
        {
            m_Picture = ItemAuthoring.Icon();
            m_Asset   = CodexAuthoring.Usual();

            CodexAuthoring.SetPicture(m_Asset, CodexAuthoring.SLIME, m_Picture);

            m_Database = CodexAuthoring.Exported(m_Asset);
        }

        [TearDown]
        public void TearDown()
        {
            m_Database.Dispose();
            Object.DestroyImmediate(m_Asset);
            ItemAuthoring.Destroy(m_Picture);
        }

        [Test]
        public void ThenItsEntriesReadBackInOrder()
        {
            ulong[] names = { Fnv1a64.Hash(CodexAuthoring.ARRIVAL), Fnv1a64.Hash(CodexAuthoring.OLD_LETTER), Fnv1a64.Hash(CodexAuthoring.SLIME) };

            Assert.That(new[] { m_Database.Entries[0].Entry, m_Database.Entries[1].Entry, m_Database.Entries[2].Entry }, Is.EqualTo(names));
        }

        [Test]
        public void ThenAnEntryKeepsItsCategory()
        {
            CodexEntryDefinition slime = CodexAuthoring.Entry(m_Database, CodexAuthoring.SLIME);

            Assert.That(slime.Category, Is.EqualTo(Fnv1a64.Hash(CodexAuthoring.BESTIARY)));
        }

        [Test]
        public void ThenItsCategoriesKeepTheirStates()
        {
            CodexCategoryDefinition quests = m_Database.GetCategory(Fnv1a64.Hash(CodexAuthoring.QUESTS));

            ulong[] states = { quests.GetStateKey(1), quests.GetStateKey(2), quests.GetStateKey(3), quests.GetStateKey(4) };
            ulong[] keys   = { Fnv1a64.Hash(CodexAuthoring.STARTED), Fnv1a64.Hash(CodexAuthoring.DONE), Fnv1a64.Hash(CodexAuthoring.FAILED), 0UL };

            Assert.That(states, Is.EqualTo(keys));
        }

        [Test]
        public void ThenAParagraphKeepsItsRange()
        {
            CodexParagraph done = CodexAuthoring.Entry(m_Database, CodexAuthoring.OLD_LETTER).Paragraphs[1];

            Assert.That(new[] { done.Shows(1), done.Shows(2), done.Shows(3) }, Is.EqualTo(new[] { false, true, false }));
        }

        [Test]
        public void ThenAParagraphKeepsItsText()
        {
            CodexParagraph beaten = CodexAuthoring.Entry(m_Database, CodexAuthoring.SLIME).Paragraphs[1];

            Assert.That(beaten.TextKey, Is.EqualTo(Fnv1a64.Hash(CodexAuthoring.SLIME_BEATEN)));
        }

        [Test]
        public void ThenItsSheetsAreListed()
        {
            Assert.That(m_Database.Sheets, Is.EqualTo(new[] { Fnv1a64.Hash("Bestiary"), Fnv1a64.Hash("Journal"), Fnv1a64.Hash("Quests") }));
        }

        [Test]
        public void ThenAnEntrysPictureComesBack()
        {
            Sprite picture = m_Database.GetPicture(Fnv1a64.Hash(CodexAuthoring.SLIME));

            Assert.That(picture.rect.size, Is.EqualTo(new Vector2(4f, 2f)));
        }

        [Test]
        public void ThenAnEntryWithNoPictureHasNone()
        {
            Assert.IsNull(m_Database.GetPicture(Fnv1a64.Hash(CodexAuthoring.ARRIVAL)));
        }

        [Test]
        public void ThenTheFileIsCurrent()
        {
            byte[] file = CodexExport.Write(m_Asset, new Databases.FakeIconEncoder(1), new EveryKey());

            Assert.IsTrue(CodexExport.IsCurrent(file, m_Asset, new Databases.FakeIconEncoder(1), new EveryKey()));
        }

        [Test]
        public void ThenAChangedPictureMakesItStale()
        {
            byte[] file = CodexExport.Write(m_Asset, new Databases.FakeIconEncoder(1), new EveryKey());

            Assert.IsFalse(CodexExport.IsCurrent(file, m_Asset, new Databases.FakeIconEncoder(2), new EveryKey()));
        }
    }
}
