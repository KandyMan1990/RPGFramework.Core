using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Databases;
using UnityEngine;

namespace RPGFramework.Core.Tests.Tooling
{
    /// <summary>The usual database, which can be exported, each test giving it one flaw that stops the export.</summary>
    internal sealed class WhenAnItemDatabaseIsChecked
    {
        private ItemDatabaseAsset m_Asset;

        [SetUp]
        public void SetUp()
        {
            m_Asset = ItemAuthoring.Usual(null);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenTheUsualDatabaseHasNoProblems()
        {
            string[] problems = ItemExport.Problems(m_Asset);

            Assert.That(problems, Is.Empty);
        }

        [Test]
        public void ThenAnItemWithNoNameIsAProblem()
        {
            ItemAuthoring.SetItemText(m_Asset, 1, ItemEntry.NAME, string.Empty);

            string[] problems = ItemExport.Problems(m_Asset);

            Assert.That(problems, Is.EqualTo(new[] { "Item 1 has no name" }));
        }

        [Test]
        public void ThenTwoItemsOfOneNameAreAProblem()
        {
            ItemAuthoring.SetItemText(m_Asset, 2, ItemEntry.NAME, ItemAuthoring.POTION);

            string[] problems = ItemExport.Problems(m_Asset);

            Assert.That(problems, Is.EqualTo(new[] { "Items 0 and 2 are both named Potion" }));
        }

        [Test]
        public void ThenAnItemWithNoKindIsAProblem()
        {
            ItemAuthoring.SetItemText(m_Asset, 1, ItemEntry.KIND, string.Empty);

            string[] problems = ItemExport.Problems(m_Asset);

            Assert.That(problems, Is.EqualTo(new[] { "Tent has no kind" }));
        }

        [Test]
        public void ThenAKindTheDatabaseDoesNotDeclareIsAProblem()
        {
            ItemAuthoring.SetItemText(m_Asset, 1, ItemEntry.KIND, "Camp");

            string[] problems = ItemExport.Problems(m_Asset);

            Assert.That(problems, Is.EqualTo(new[] { "Tent is of kind 'Camp', which the database does not declare" }));
        }

        [Test]
        public void ThenAKeyNotWrittenSheetSlashKeyIsAProblem()
        {
            ItemAuthoring.SetItemText(m_Asset, 0, ItemEntry.DESCRIPTION_KEY, "PotionHelp");

            string[] problems = ItemExport.Problems(m_Asset);

            Assert.That(problems, Is.EqualTo(new[] { "Potion's description key 'PotionHelp' is not written Sheet/Key" }));
        }

        [Test]
        public void ThenTwoKindsOfOneNameAreAProblem()
        {
            ItemAuthoring.AddKind(m_Asset, ItemAuthoring.RECOVERY, null);

            string[] problems = ItemExport.Problems(m_Asset);

            Assert.That(problems, Is.EqualTo(new[] { "Kinds 0 and 2 are both named Recovery" }));
        }

        [Test]
        public void ThenAnEffectWithNoNameIsAProblem()
        {
            ItemAuthoring.AddEffect(m_Asset, string.Empty, 0, string.Empty, ItemArgumentKind.None, string.Empty, ItemArgumentKind.None);

            string[] problems = ItemExport.Problems(m_Asset);

            Assert.That(problems, Is.EqualTo(new[] { "Effect 2 has no name" }));
        }

        [Test]
        public void ThenTwoEffectsOfOneNameAreAProblem()
        {
            ItemAuthoring.AddEffect(m_Asset, ItemAuthoring.HEAL, 0, string.Empty, ItemArgumentKind.None, string.Empty, ItemArgumentKind.None);

            string[] problems = ItemExport.Problems(m_Asset);

            Assert.That(problems, Is.EqualTo(new[] { "Effects 0 and 2 are both named Heal" }));
        }

        [Test]
        public void ThenAnItemUsableInTheMenuWithNoEffectIsAProblem()
        {
            ItemAuthoring.SetItemEffect(m_Asset, 0, string.Empty, ItemTarget.One, false);

            string[] problems = ItemExport.Problems(m_Asset);

            Assert.That(problems, Is.EqualTo(new[] { "Potion can be used in the menu but has no effect" }));
        }

        [Test]
        public void ThenAnEffectTheDatabaseDoesNotDeclareIsAProblem()
        {
            ItemAuthoring.SetItemEffect(m_Asset, 1, "Fly", ItemTarget.All, false);

            string[] problems = ItemExport.Problems(m_Asset);

            Assert.That(problems, Is.EqualTo(new[] { "Tent's effect 'Fly' is not one the database declares" }));
        }

        [Test]
        public void ThenANameArgumentLeftEmptyIsAProblem()
        {
            ItemAuthoring.AddEffect(m_Asset, "Battle", 0, "Encounter", ItemArgumentKind.Name, string.Empty, ItemArgumentKind.None);
            ItemAuthoring.SetItemEffect(m_Asset, 2, "Battle", ItemTarget.None, false);

            string[] problems = ItemExport.Problems(m_Asset);

            Assert.That(problems, Is.EqualTo(new[] { "Key's Encounter names nothing" }));
        }

        [Test]
        public void ThenFindingAMemberForAnItemNotUsedOnOneIsAProblem()
        {
            ItemAuthoring.SetItemEffect(m_Asset, 1, ItemAuthoring.CAMP, ItemTarget.All, true);

            string[] problems = ItemExport.Problems(m_Asset);

            Assert.That(problems, Is.EqualTo(new[] { "Tent starts on a member it would change, but is not used on one member" }));
        }
    }
}
