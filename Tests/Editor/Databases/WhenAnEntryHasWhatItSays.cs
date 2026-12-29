using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Tooling;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>A Potion and the spell Mend, with what the menu says as each is used, exported and read back as a player reads them.</summary>
    internal sealed class WhenAnEntryHasWhatItSays
    {
        private const string USED      = "Notices/Used";
        private const string NO_EFFECT = "Items/PotionNoEffect";
        private const string REFUSED   = "Refusals/Potion";

        private ItemDatabaseAsset  m_Items;
        private SpellDatabaseAsset m_Spells;
        private IItemDatabase      m_ItemDatabase;
        private ISpellDatabase     m_SpellDatabase;

        [SetUp]
        public void SetUp()
        {
            m_Items  = ItemAuthoring.Usual(null);
            m_Spells = SpellAuthoring.Usual();

            ItemAuthoring.SetItemText(m_Items, 0, ItemEntry.USED_TEXT, USED);
            ItemAuthoring.SetItemText(m_Items, 0, ItemEntry.NO_EFFECT_TEXT, NO_EFFECT);
            ItemAuthoring.SetItemText(m_Items, 0, ItemEntry.REFUSED_TEXT, REFUSED);
            SpellAuthoring.SetSpellText(m_Spells, SpellAuthoring.MEND_SPELL, SpellEntry.USED_TEXT, USED);
            SpellAuthoring.SetSpellText(m_Spells, SpellAuthoring.MEND_SPELL, SpellEntry.NO_EFFECT_TEXT, NO_EFFECT);

            m_ItemDatabase  = ItemFile.Read(ItemExport.Write(m_Items, new FakeIconEncoder(1), new EveryKey()));
            m_SpellDatabase = SpellFile.Read(SpellExport.Write(m_Spells, new EveryKey()));
        }

        [TearDown]
        public void TearDown()
        {
            m_ItemDatabase.Dispose();
            Object.DestroyImmediate(m_Items);
            Object.DestroyImmediate(m_Spells);
        }

        [Test]
        public void ThenTheItemHoldsEachAsItsHash()
        {
            m_ItemDatabase.TryGetDefinition(Fnv1a64.Hash(ItemAuthoring.POTION), out ItemDefinition potion);

            Assert.That(potion.UsedTextKey, Is.EqualTo(Fnv1a64.Hash(USED)));
            Assert.That(potion.NoEffectTextKey, Is.EqualTo(Fnv1a64.Hash(NO_EFFECT)));
            Assert.That(potion.RefusedTextKey, Is.EqualTo(Fnv1a64.Hash(REFUSED)));
        }

        [Test]
        public void ThenTheSpellHoldsEachAsItsHash()
        {
            m_SpellDatabase.TryGetDefinition(Fnv1a64.Hash(SpellAuthoring.MEND), out SpellDefinition mend);

            Assert.That(mend.UsedTextKey, Is.EqualTo(Fnv1a64.Hash(USED)));
            Assert.That(mend.NoEffectTextKey, Is.EqualTo(Fnv1a64.Hash(NO_EFFECT)));
        }

        [Test]
        public void ThenAnItemWithNothingToSayHoldsZero()
        {
            m_ItemDatabase.TryGetDefinition(Fnv1a64.Hash(ItemAuthoring.TENT), out ItemDefinition tent);

            Assert.That(tent.UsedTextKey, Is.Zero);
            Assert.That(tent.NoEffectTextKey, Is.Zero);
            Assert.That(tent.RefusedTextKey, Is.Zero);
        }

        [Test]
        public void ThenTheRestOfTheItemIsAsItWas()
        {
            m_ItemDatabase.TryGetDefinition(Fnv1a64.Hash(ItemAuthoring.POTION), out ItemDefinition potion);

            Assert.That(potion.Kind, Is.EqualTo(Fnv1a64.Hash(ItemAuthoring.RECOVERY)));
            Assert.That(potion.Price, Is.EqualTo(ItemAuthoring.POTION_PRICE));
            Assert.That(potion.FirstArgument, Is.EqualTo(ItemAuthoring.HEAL_AMOUNT));
        }

        [Test]
        public void ThenTheSheetsTheyAreInAreLoadedWithTheRest()
        {
            Assert.That(m_ItemDatabase.Sheets, Is.EqualTo(new[] { Fnv1a64.Hash("Camp"), Fnv1a64.Hash("Items"), Fnv1a64.Hash("Notices"), Fnv1a64.Hash("Refusals") }));
        }
    }
}
