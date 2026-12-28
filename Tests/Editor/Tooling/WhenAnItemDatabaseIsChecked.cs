using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Items;
using RPGFramework.Core.Tests.Databases;
using RPGFramework.Core.Tests.Statuses;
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
            string[] problems = ItemExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.Empty);
        }

        [Test]
        public void ThenAnItemWithNoNameIsAProblem()
        {
            ItemAuthoring.SetItemText(m_Asset, 1, ItemEntry.NAME, string.Empty);

            string[] problems = ItemExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Item 1 has no name" }));
        }

        [Test]
        public void ThenTwoItemsOfOneNameAreAProblem()
        {
            ItemAuthoring.SetItemText(m_Asset, 2, ItemEntry.NAME, ItemAuthoring.POTION);

            string[] problems = ItemExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Items 0 and 2 are both named Potion" }));
        }

        [Test]
        public void ThenAnItemWithNoKindIsAProblem()
        {
            ItemAuthoring.SetItemText(m_Asset, 1, ItemEntry.KIND, string.Empty);

            string[] problems = ItemExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Tent has no kind" }));
        }

        [Test]
        public void ThenAKindTheDatabaseDoesNotDeclareIsAProblem()
        {
            ItemAuthoring.SetItemText(m_Asset, 1, ItemEntry.KIND, "Camp");

            string[] problems = ItemExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Tent is of kind 'Camp', which the database does not declare" }));
        }

        [Test]
        public void ThenAKeyNotWrittenSheetSlashKeyIsAProblem()
        {
            ItemAuthoring.SetItemText(m_Asset, 0, ItemEntry.DESCRIPTION_KEY, "PotionHelp");

            string[] problems = ItemExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Potion's description key 'PotionHelp' is not written Sheet/Key" }));
        }

        [Test]
        public void ThenAKeyInNoSheetIsAProblem()
        {
            ItemAuthoring.SetItemText(m_Asset, 0, ItemEntry.DESCRIPTION_KEY, "Items/Missing");

            string[] problems = ItemExport.Problems(m_Asset, new FakeStatusNames(), new EveryKeyBut("Items/Missing"));

            Assert.That(problems, Is.EqualTo(new[] { "Potion's description key 'Items/Missing' is in no sheet: add it to the spreadsheet, then pull and generate the text" }));
        }

        [Test]
        public void ThenTwoKindsOfOneNameAreAProblem()
        {
            ItemAuthoring.AddKind(m_Asset, ItemAuthoring.RECOVERY, null);

            string[] problems = ItemExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Kinds 0 and 2 are both named Recovery" }));
        }

        [Test]
        public void ThenAnEffectWithNoNameIsAProblem()
        {
            ItemAuthoring.AddEffect(m_Asset, string.Empty, 0, string.Empty, EffectArgumentKind.None, string.Empty, EffectArgumentKind.None);

            string[] problems = ItemExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Effect 2 has no name" }));
        }

        [Test]
        public void ThenTwoEffectsOfOneNameAreAProblem()
        {
            ItemAuthoring.AddEffect(m_Asset, ItemAuthoring.HEAL, 0, ItemAuthoring.AMOUNT, EffectArgumentKind.Number, ItemAuthoring.PERCENT, EffectArgumentKind.Number);

            string[] problems = ItemExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Effects 0 and 2 are both named Heal" }));
        }

        [Test]
        public void ThenOneOfCoresEffectsDeclaredOtherwiseIsAProblem()
        {
            ItemAuthoring.AddEffect(m_Asset, CoreItemEffects.REVIVE, 0, "Amount", EffectArgumentKind.Number, string.Empty, EffectArgumentKind.None);

            string[] problems = ItemExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Revive is Core's effect, which reads Share, a number, and Of, a number: Add Core's Effects declares it so" }));
        }

        [Test]
        public void ThenAHealOfNothingIsAProblem()
        {
            ItemAuthoring.SetItemNumber(m_Asset, 0, ItemEntry.FIRST_ARGUMENT, 0);

            string[] problems = ItemExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Potion heals nothing: give it an Amount, a Percent or both" }));
        }

        [Test]
        public void ThenAHealBelowZeroIsAProblem()
        {
            ItemAuthoring.SetItemNumber(m_Asset, 0, ItemEntry.SECOND_ARGUMENT, -10);

            string[] problems = ItemExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Potion's Amount and Percent cannot be below 0" }));
        }

        [Test]
        public void ThenAReviveOfNothingIsAProblem()
        {
            AddRevive(1, 0);

            string[] problems = ItemExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Key's Of must be above 0: 8 for a Share of 1 to revive with an eighth" }));
        }

        [Test]
        public void ThenAShareBelowZeroIsAProblem()
        {
            AddRevive(-1, 8);

            string[] problems = ItemExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Key's Share cannot be below 0" }));
        }

        [Test]
        public void ThenAnItemUsableInTheMenuWithNoEffectIsAProblem()
        {
            ItemAuthoring.SetItemEffect(m_Asset, 0, string.Empty, ItemTarget.One, false);

            string[] problems = ItemExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Potion can be used in the menu but has no effect" }));
        }

        [Test]
        public void ThenAnEffectTheDatabaseDoesNotDeclareIsAProblem()
        {
            ItemAuthoring.SetItemEffect(m_Asset, 1, "Fly", ItemTarget.All, false);

            string[] problems = ItemExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Tent's effect 'Fly' is not one the database declares" }));
        }

        [Test]
        public void ThenANameArgumentLeftEmptyIsAProblem()
        {
            ItemAuthoring.AddEffect(m_Asset, "Battle", 0, "Encounter", EffectArgumentKind.Name, string.Empty, EffectArgumentKind.None);
            ItemAuthoring.SetItemEffect(m_Asset, 2, "Battle", ItemTarget.None, false);

            string[] problems = ItemExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Key's Encounter names nothing" }));
        }

        [Test]
        public void ThenFindingAMemberForAnItemNotUsedOnOneIsAProblem()
        {
            ItemAuthoring.SetItemEffect(m_Asset, 1, ItemAuthoring.CAMP, ItemTarget.All, true);

            string[] problems = ItemExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Tent starts on a member it would change, but is not used on one member" }));
        }

        // Core's Revive, declared as Core reads it, on the Key.
        private void AddRevive(long share, long of)
        {
            ItemAuthoring.AddEffect(m_Asset, CoreItemEffects.REVIVE, 0, CoreEffectDeclarations.SHARE, EffectArgumentKind.Number, CoreEffectDeclarations.OF, EffectArgumentKind.Number);
            ItemAuthoring.SetItemEffect(m_Asset, 2, CoreItemEffects.REVIVE, ItemTarget.One, false);
            ItemAuthoring.SetItemNumber(m_Asset, 2, ItemEntry.FIRST_ARGUMENT, share);
            ItemAuthoring.SetItemNumber(m_Asset, 2, ItemEntry.SECOND_ARGUMENT, of);
        }
    }
}
