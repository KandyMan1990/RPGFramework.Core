using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Databases;
using RPGFramework.Core.Tests.Statuses;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Core.Tests.Tooling
{
    /// <summary>
    /// The usual items, a Potion whose effect is given two numbers, a Tent whose is given a yes or a no, and a Key with no
    /// effect, their descriptions as each test writes them.
    /// </summary>
    internal sealed class WhenADescriptionAsksForANumberItLacks
    {
        private const int KEY_ITEM = 2;

        private ItemDatabaseAsset m_Asset;
        private WrittenTexts      m_Texts;

        [SetUp]
        public void SetUp()
        {
            m_Asset = ItemAuthoring.Usual(null);

            ItemAuthoring.SetItemText(m_Asset, KEY_ITEM, ItemEntry.DESCRIPTION_KEY, "Items/KeyHelp");

            m_Texts = new WrittenTexts().Add(ItemAuthoring.POTION_NAME,        "Potion")
                                        .Add(ItemAuthoring.POTION_DESCRIPTION, "Restores {Amount} HP and {Amount 2}%.")
                                        .Add(ItemAuthoring.TENT_NAME,          "Tent")
                                        .Add(ItemAuthoring.TENT_DESCRIPTION,   "Restores everyone.")
                                        .Add(ItemAuthoring.KEY_NAME,           "Key")
                                        .Add("Items/KeyHelp",                  "Opens the cellar.");
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenNumbersTheEffectIsGivenAreNoProblem()
        {
            Assert.That(ItemExport.Problems(m_Asset, new FakeStatusNames(), m_Texts.Texts), Is.Empty);
        }

        [Test]
        public void ThenAYesOrNoIsNoNumber()
        {
            m_Texts.Add(ItemAuthoring.TENT_DESCRIPTION, "Restores {Amount} HP.", "Tout le monde.");

            string[] problems = ItemExport.Problems(m_Asset, new FakeStatusNames(), m_Texts.Texts);

            Assert.That(problems, Has.Length.EqualTo(1));
            Assert.That(problems[0], Does.StartWith("Tent's description key 'Camp/TentHelp', in en-GB: {Amount} has no number here"));
        }

        [Test]
        public void ThenAnItemWithNoEffectHasNone()
        {
            m_Texts.Add("Items/KeyHelp", "Opens {Amount} doors.", string.Empty);

            Assert.That(ItemExport.Problems(m_Asset, new FakeStatusNames(), m_Texts.Texts), Has.Length.EqualTo(1));
        }

        [Test]
        public void ThenATypingCommandIsAProblemInEachLanguage()
        {
            m_Texts.Add(ItemAuthoring.POTION_DESCRIPTION, "Restores{Wait 1} HP.");

            Assert.That(ItemExport.Problems(m_Asset, new FakeStatusNames(), m_Texts.Texts), Has.Length.EqualTo(2));
        }

        [Test]
        public void ThenANameHoldingACommandIsAProblem()
        {
            m_Texts.Add(ItemAuthoring.POTION_NAME, "{Colour red}Potion{/Colour}", "Potion");

            string[] problems = ItemExport.Problems(m_Asset, new FakeStatusNames(), m_Texts.Texts);

            Assert.That(problems, Is.EqualTo(new[] { "Potion's name key 'Items/Potion', in en-GB: it holds a command, but is shown as written, braces and all" }));
        }

        [Test]
        public void ThenAWordWhoseOwnTextHoldsACommandIsAProblem()
        {
            m_Texts.Add("Items/KeyHelp", "As good as a {Text Items/Potion}: {Text Items/PotionHelp}", string.Empty);

            string[] problems = ItemExport.Problems(m_Asset, new FakeStatusNames(), m_Texts.Texts);

            Assert.That(problems, Has.Length.EqualTo(1));
            Assert.That(problems[0], Does.Contain("it names [Items/PotionHelp], whose own words hold a command"));
        }

        [Test]
        public void ThenAWordNoSheetHoldsIsAProblem()
        {
            m_Texts.Add("Items/KeyHelp", "A {Text Items/Poison}.", string.Empty);

            string[] problems = ItemExport.Problems(m_Asset, new FakeStatusNames(), m_Texts.Texts);

            Assert.That(problems, Has.Length.EqualTo(1));
            Assert.That(problems[0], Does.Contain("it names [Items/Poison], which no sheet holds"));
        }

        [Test]
        public void ThenTheFileListsTheSheetsItsDescriptionsName()
        {
            m_Texts.Add("Places/Cellar", "the cellar").Add("Items/KeyHelp", "Opens {Text Places/Cellar}.");

            IItemDatabase database = ItemFile.Read(ItemExport.Write(m_Asset, new FakeIconEncoder(1), m_Texts.Texts));
            ulong[]       sheets   = database.Sheets;

            database.Dispose();

            Assert.That(sheets, Is.EqualTo(new[] { Fnv1a64.Hash("Camp"), Fnv1a64.Hash("Items"), Fnv1a64.Hash("Places") }));
        }

        [Test]
        public void ThenAFileWrittenBeforeADescriptionNamedASheetIsStale()
        {
            byte[] file = ItemExport.Write(m_Asset, new FakeIconEncoder(1), m_Texts.Texts);

            m_Texts.Add("Places/Cellar", "the cellar").Add("Items/KeyHelp", "Opens {Text Places/Cellar}.");

            Assert.That(ItemExport.IsCurrent(file, m_Asset, new FakeIconEncoder(1), m_Texts.Texts), Is.False);
        }

        [Test]
        public void ThenAMessageHasNoNumberEither()
        {
            Assert.That(m_Texts.Messages.ValidateMessage("Restores {Amount} HP.", WrittenTexts.ENGLISH), Has.Length.EqualTo(1));
        }

        [Test]
        public void ThenAsTextArrivesItIsLeftToWhereItIsUsed()
        {
            Assert.That(m_Texts.Messages.Validate("Restores {Amount} HP.", WrittenTexts.ENGLISH), Is.Empty);
        }
    }
}
