using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Databases;
using RPGFramework.Core.Tests.Statuses;
using UnityEngine;

namespace RPGFramework.Core.Tests.Tooling
{
    /// <summary>
    /// The usual items, a Potion used on one member and a Tent used on all of them, each with something to say, and a spell
    /// cast on one, in sheets that hold every text.
    /// </summary>
    internal sealed class WhenAnItemUsedOnEveryoneNamesSomeone
    {
        private const int POTION = 0;
        private const int TENT   = 1;

        private const string NAMES_SOMEONE = "Items/NamesSomeone";
        private const string NAMES_NO_ONE  = "Items/NamesNoOne";

        private ItemDatabaseAsset m_Asset;
        private WrittenTexts      m_Texts;

        [SetUp]
        public void SetUp()
        {
            m_Asset = ItemAuthoring.Usual(null);
            m_Texts = new WrittenTexts().Add(ItemAuthoring.POTION_NAME,        "Potion")
                                        .Add(ItemAuthoring.POTION_DESCRIPTION, "Restores {Amount} HP.")
                                        .Add(ItemAuthoring.TENT_NAME,          "Tent")
                                        .Add(ItemAuthoring.TENT_DESCRIPTION,   "Restores everyone.")
                                        .Add(ItemAuthoring.KEY_NAME,           "Key")
                                        .Add(NAMES_SOMEONE,                    "{Name} feels better.")
                                        .Add(NAMES_NO_ONE,                     "Everyone feels better.");
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenItIsAProblem()
        {
            string[] problems = Problems(TENT, ItemEntry.USED_TEXT, NAMES_SOMEONE);

            Assert.That(problems, Has.Length.EqualTo(2));
            Assert.That(problems[0], Does.StartWith("Tent's used text 'Items/NamesSomeone', in en-GB: {Name} has no name here"));
        }

        [Test]
        public void ThenOneThatNamesNoOneIsNone()
        {
            Assert.That(Problems(TENT, ItemEntry.USED_TEXT, NAMES_NO_ONE), Is.Empty);
        }

        [TestCase(ItemEntry.USED_TEXT)]
        [TestCase(ItemEntry.NO_EFFECT_TEXT)]
        public void ThenAnItemUsedOnOneMemberMayNameThem(string field)
        {
            Assert.That(Problems(POTION, field, NAMES_SOMEONE), Is.Empty);
        }

        [Test]
        public void ThenARefusalNamesNoOneWhoeverTheItemIsUsedOn()
        {
            string[] problems = Problems(POTION, ItemEntry.REFUSED_TEXT, NAMES_SOMEONE);

            Assert.That(problems, Has.Length.EqualTo(2));
            Assert.That(problems[0], Does.StartWith("Potion's refused text"));
        }

        [Test]
        public void ThenATextNoSheetHoldsIsAProblem()
        {
            string[] problems = Problems(POTION, ItemEntry.USED_TEXT, "Items/Missing");

            Assert.That(problems, Is.EqualTo(new[] { "Potion's used text 'Items/Missing' is in no sheet: add it to the spreadsheet, then pull and generate the text" }));
        }

        [Test]
        public void ThenASpellCastOnAllIsAProblemToo()
        {
            SpellDatabaseAsset spells = SpellAuthoring.Usual();

            SpellAuthoring.SetSpellEffect(spells, SpellAuthoring.MEND_SPELL, SpellAuthoring.HEAL, ItemTarget.All, false);
            SpellAuthoring.SetSpellText(spells, SpellAuthoring.MEND_SPELL, SpellEntry.NO_EFFECT_TEXT, NAMES_SOMEONE);

            m_Texts.Add(SpellAuthoring.MEND_NAME, "Mend").Add(SpellAuthoring.MEND_DESCRIPTION, "Heals.");

            string[] problems = SpellExport.Problems(spells, new FakeStatusNames(), m_Texts.Texts);

            Object.DestroyImmediate(spells);

            Assert.That(problems, Has.Some.StartsWith("Mend's no effect text 'Items/NamesSomeone', in en-GB: {Name} has no name here"));
        }

        private string[] Problems(int item, string field, string key)
        {
            ItemAuthoring.SetItemText(m_Asset, item, field, key);

            return ItemExport.Problems(m_Asset, new FakeStatusNames(), m_Texts.Texts);
        }
    }
}
