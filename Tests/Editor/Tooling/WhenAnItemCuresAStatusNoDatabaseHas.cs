using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Items;
using RPGFramework.Core.Tests.Databases;
using RPGFramework.Core.Tests.Statuses;
using RPGFramework.Hashing;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Tooling
{
    /// <summary>
    /// The Key of the usual item database given Core's Cure, naming what each test gives it, in a project whose statuses
    /// are Berserk, Poison and Silence.
    /// </summary>
    internal sealed class WhenAnItemCuresAStatusNoDatabaseHas
    {
        private const int KEY = 2;

        private ItemDatabaseAsset m_Asset;

        [SetUp]
        public void SetUp()
        {
            m_Asset = ItemAuthoring.Usual(null);

            SerializedObject database = new SerializedObject(m_Asset);

            CoreEffectDeclarations.AddTo(database, ItemDatabaseAsset.EFFECTS, CoreEffectDeclarations.Items);
            ItemAuthoring.SetItemEffect(m_Asset, KEY, CoreItemEffects.CURE, ItemTarget.One, true);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenItIsRefused()
        {
            Name("Posion");

            Assert.That(Problems(), Is.EqualTo(new[] { "Key's Status is 'Posion', which is no status of the Status Database's" }));
        }

        [Test]
        public void ThenOneItHasIsAllowed()
        {
            Name(FakeStatusNames.POISON);

            Assert.That(Problems(), Is.Empty);
        }

        [Test]
        public void ThenOneThatEndsWithTheBattleIsAllowed()
        {
            Name(FakeStatusNames.BERSERK);

            Assert.That(Problems(), Is.Empty);
        }

        [Test]
        public void ThenEveryStatusIsAllowed()
        {
            Name(string.Empty);

            Assert.That(Problems(), Is.Empty);
        }

        [Test]
        public void ThenTheFileHoldsTheStatussHash()
        {
            Name(FakeStatusNames.POISON);

            Assert.That(ExportedArgument(), Is.EqualTo(unchecked((long)Fnv1a64.Hash(FakeStatusNames.POISON))));
        }

        [Test]
        public void ThenTheFileHoldsZeroForEveryStatus()
        {
            Name(string.Empty);

            Assert.That(ExportedArgument(), Is.Zero);
        }

        private void Name(string status)
        {
            ItemAuthoring.SetItemName(m_Asset, KEY, ItemEntry.FIRST_ARGUMENT, status);
        }

        private string[] Problems() => ItemExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

        private long ExportedArgument()
        {
            byte[]        file     = ItemExport.Write(m_Asset, new FakeIconEncoder(1), new EveryKey());
            IItemDatabase database = ItemFile.Read(file);

            database.TryGetDefinition(Fnv1a64.Hash("Key"), out ItemDefinition key);

            return key.FirstArgument;
        }
    }
}
