using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Tooling;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>The usual spell database exported and read back as a player reads it.</summary>
    internal sealed class WhenTheSpellFileIsWrittenAndRead
    {
        private SpellDatabaseAsset m_Asset;
        private ISpellDatabase     m_Database;
        private ulong              m_Mend;
        private ulong              m_Soothe;
        private ulong              m_Ember;

        [SetUp]
        public void SetUp()
        {
            m_Asset = SpellAuthoring.Usual();

            byte[] file = SpellExport.Write(m_Asset, new EveryKey());

            m_Database = SpellFile.Read(file);
            m_Mend     = Fnv1a64.Hash(SpellAuthoring.MEND);
            m_Soothe   = Fnv1a64.Hash(SpellAuthoring.SOOTHE);
            m_Ember    = Fnv1a64.Hash(SpellAuthoring.EMBER);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenEverySpellIsFoundByItsName()
        {
            bool mend   = m_Database.TryGetDefinition(m_Mend, out _);
            bool soothe = m_Database.TryGetDefinition(m_Soothe, out _);
            bool ember  = m_Database.TryGetDefinition(m_Ember, out _);

            Assert.That(mend && soothe && ember, Is.True);
        }

        [Test]
        public void ThenASpellHoldsItsOwnName()
        {
            m_Database.TryGetDefinition(m_Soothe, out SpellDefinition definition);

            Assert.That(definition.Spell, Is.EqualTo(m_Soothe));
        }

        [Test]
        public void ThenASpellHoldsItsKeysAsTheirHashes()
        {
            ulong name        = Fnv1a64.Hash(SpellAuthoring.MEND_NAME);
            ulong description = Fnv1a64.Hash(SpellAuthoring.MEND_DESCRIPTION);

            m_Database.TryGetDefinition(m_Mend, out SpellDefinition mend);

            Assert.That(mend.NameKey, Is.EqualTo(name));
            Assert.That(mend.DescriptionKey, Is.EqualTo(description));
        }

        [Test]
        public void ThenASpellWithNoDescriptionHoldsZero()
        {
            m_Database.TryGetDefinition(m_Ember, out SpellDefinition ember);

            Assert.That(ember.DescriptionKey, Is.Zero);
        }

        [Test]
        public void ThenWhereEachSpellCanBeCastComesBack()
        {
            m_Database.TryGetDefinition(m_Mend, out SpellDefinition mend);
            m_Database.TryGetDefinition(m_Soothe, out SpellDefinition soothe);
            m_Database.TryGetDefinition(m_Ember, out SpellDefinition ember);

            Assert.That(new[] { mend.UsableInMenu, soothe.UsableInMenu, ember.UsableInMenu }, Is.EqualTo(new[] { true, true, false }));
            Assert.That(new[] { mend.UsableInBattle, soothe.UsableInBattle, ember.UsableInBattle }, Is.EqualTo(new[] { true, false, true }));
        }

        [Test]
        public void ThenEachSpellHoldsItsPlace()
        {
            m_Database.TryGetDefinition(m_Mend, out SpellDefinition mend);
            m_Database.TryGetDefinition(m_Soothe, out SpellDefinition soothe);
            m_Database.TryGetDefinition(m_Ember, out SpellDefinition ember);

            Assert.That(new[] { mend.Order, soothe.Order, ember.Order }, Is.EqualTo(new[] { 0, 1, 2 }));
        }

        [Test]
        public void ThenEverySheetTheKeysAreInIsNamedOnceInOrder()
        {
            Assert.That(m_Database.Sheets, Is.EqualTo(new[] { Fnv1a64.Hash("Magic"), Fnv1a64.Hash("Spells") }));
        }

        [Test]
        public void ThenASpellTheDatabaseDoesNotHaveIsNotFound()
        {
            ulong flare = Fnv1a64.Hash("Flare");
            bool  found = m_Database.TryGetDefinition(flare, out SpellDefinition definition);

            Assert.That(found, Is.False);
            Assert.That(definition, Is.Null);
        }
    }
}
