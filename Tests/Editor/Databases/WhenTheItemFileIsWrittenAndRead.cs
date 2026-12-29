using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Tooling;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>The usual database exported and read back as a player reads it.</summary>
    internal sealed class WhenTheItemFileIsWrittenAndRead
    {
        private Sprite            m_Icon;
        private ItemDatabaseAsset m_Asset;
        private IItemDatabase     m_Database;
        private ulong             m_Potion;
        private ulong             m_Tent;
        private ulong             m_Key;

        [SetUp]
        public void SetUp()
        {
            m_Icon  = ItemAuthoring.Icon();
            m_Asset = ItemAuthoring.Usual(m_Icon);

            byte[] file = ItemExport.Write(m_Asset, new FakeIconEncoder(1), new EveryKey());

            m_Database = ItemFile.Read(file);
            m_Potion   = Fnv1a64.Hash(ItemAuthoring.POTION);
            m_Tent     = Fnv1a64.Hash(ItemAuthoring.TENT);
            m_Key      = Fnv1a64.Hash(ItemAuthoring.KEY);
        }

        [TearDown]
        public void TearDown()
        {
            m_Database.Dispose();
            Object.DestroyImmediate(m_Asset);
            ItemAuthoring.Destroy(m_Icon);
        }

        [Test]
        public void ThenEveryItemIsFoundByItsName()
        {
            bool potion = m_Database.TryGetDefinition(m_Potion, out _);
            bool tent   = m_Database.TryGetDefinition(m_Tent, out _);
            bool key    = m_Database.TryGetDefinition(m_Key, out _);

            Assert.That(potion && tent && key, Is.True);
        }

        [Test]
        public void ThenAnItemHoldsItsOwnName()
        {
            m_Database.TryGetDefinition(m_Tent, out ItemDefinition definition);

            Assert.That(definition.Item, Is.EqualTo(m_Tent));
        }

        [Test]
        public void ThenAnItemHoldsItsKeysAsTheirHashes()
        {
            ulong name        = Fnv1a64.Hash(ItemAuthoring.POTION_NAME);
            ulong description = Fnv1a64.Hash(ItemAuthoring.POTION_DESCRIPTION);

            m_Database.TryGetDefinition(m_Potion, out ItemDefinition potion);

            Assert.That(potion.NameKey, Is.EqualTo(name));
            Assert.That(potion.DescriptionKey, Is.EqualTo(description));
        }

        [Test]
        public void ThenAnItemWithNoDescriptionHoldsZero()
        {
            m_Database.TryGetDefinition(m_Key, out ItemDefinition key);

            Assert.That(key.DescriptionKey, Is.Zero);
        }

        [Test]
        public void ThenAnItemHoldsItsKind()
        {
            ulong kind = Fnv1a64.Hash(ItemAuthoring.KEY_KIND);

            m_Database.TryGetDefinition(m_Key, out ItemDefinition key);

            Assert.That(key.Kind, Is.EqualTo(kind));
        }

        [Test]
        public void ThenWhereEachItemCanBeUsedComesBack()
        {
            m_Database.TryGetDefinition(m_Potion, out ItemDefinition potion);
            m_Database.TryGetDefinition(m_Tent, out ItemDefinition tent);
            m_Database.TryGetDefinition(m_Key, out ItemDefinition key);

            Assert.That(new[] { potion.UsableInMenu, tent.UsableInMenu, key.UsableInMenu }, Is.EqualTo(new[] { true, true, false }));
            Assert.That(new[] { potion.UsableInBattle, tent.UsableInBattle, key.UsableInBattle }, Is.EqualTo(new[] { true, false, false }));
        }

        [Test]
        public void ThenEachItemHoldsItsPlaceAndItsKinds()
        {
            m_Database.TryGetDefinition(m_Potion, out ItemDefinition potion);
            m_Database.TryGetDefinition(m_Tent, out ItemDefinition tent);
            m_Database.TryGetDefinition(m_Key, out ItemDefinition key);

            Assert.That(new[] { potion.Order, tent.Order, key.Order }, Is.EqualTo(new[] { 0, 1, 2 }));
            Assert.That(new[] { potion.KindOrder, tent.KindOrder, key.KindOrder }, Is.EqualTo(new[] { 0, 0, 1 }));
        }

        [Test]
        public void ThenEverySheetTheKeysAreInIsNamedOnceInOrder()
        {
            Assert.That(m_Database.Sheets, Is.EqualTo(new[] { Fnv1a64.Hash("Camp"), Fnv1a64.Hash("Items") }));
        }

        [Test]
        public void ThenAnItemTheDatabaseDoesNotHaveIsNotFound()
        {
            ulong elixir = Fnv1a64.Hash("Elixir");
            bool  found  = m_Database.TryGetDefinition(elixir, out ItemDefinition definition);

            Assert.That(found, Is.False);
            Assert.That(definition, Is.Null);
        }
    }
}
