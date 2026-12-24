using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Tooling;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>
    /// The usual database with a third effect, Battle, reading an Encounter's name and a Count, and a Horn using it on no
    /// one; the Potion starting on a member it would change; and the Tent usable anywhere, written 5 where a yes is kept,
    /// and a number left in its second argument, which Camp reads nothing from. Exported and read back as a player reads
    /// it.
    /// </summary>
    internal sealed class WhenAnItemFileHoldsEffects
    {
        private const string BATTLE    = "Battle";
        private const string HORN      = "Horn";
        private const string ENCOUNTER = "Ambush";
        private const long   COUNT     = 3;
        private const int    HORN_ITEM = 3;
        private const int    TENT_ITEM = 1;

        private ItemDatabaseAsset m_Asset;
        private IItemDatabase     m_Database;

        [SetUp]
        public void SetUp()
        {
            m_Asset = ItemAuthoring.Usual(null);

            ItemAuthoring.AddEffect(m_Asset, BATTLE, 0, "Encounter", EffectArgumentKind.Name, "Count", EffectArgumentKind.Number);
            ItemAuthoring.AddItem(m_Asset, HORN, "Items/Horn", string.Empty, ItemAuthoring.KEY_KIND, true, false);
            ItemAuthoring.SetItemEffect(m_Asset, HORN_ITEM, BATTLE, ItemTarget.None, false);
            ItemAuthoring.SetItemName(m_Asset, HORN_ITEM, ItemEntry.FIRST_ARGUMENT, ENCOUNTER);
            ItemAuthoring.SetItemNumber(m_Asset, HORN_ITEM, ItemEntry.SECOND_ARGUMENT, COUNT);

            ItemAuthoring.SetItemEffect(m_Asset, 0, ItemAuthoring.HEAL, ItemTarget.One, true);
            ItemAuthoring.SetItemNumber(m_Asset, TENT_ITEM, ItemEntry.FIRST_ARGUMENT, 5);
            ItemAuthoring.SetItemNumber(m_Asset, TENT_ITEM, ItemEntry.SECOND_ARGUMENT, 9);

            byte[] file = ItemExport.Write(m_Asset, new FakeIconEncoder(1), new EveryKey());

            m_Database = ItemFile.Read(file);
        }

        [TearDown]
        public void TearDown()
        {
            m_Database.Dispose();
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenAnItemHoldsItsEffect()
        {
            ItemDefinition potion = Definition(ItemAuthoring.POTION);

            Assert.That(potion.Effect, Is.EqualTo(Fnv1a64.Hash(ItemAuthoring.HEAL)));
        }

        [Test]
        public void ThenAnItemWithNoEffectHoldsZero()
        {
            ItemDefinition key = Definition(ItemAuthoring.KEY);

            Assert.That(key.Effect, Is.Zero);
        }

        [Test]
        public void ThenEachItemHoldsWhomItIsUsedOn()
        {
            ItemTarget[] targets = { Definition(ItemAuthoring.POTION).Target, Definition(ItemAuthoring.TENT).Target, Definition(HORN).Target };

            Assert.That(targets, Is.EqualTo(new[] { ItemTarget.One, ItemTarget.All, ItemTarget.None }));
        }

        [Test]
        public void ThenWhetherChoosingWhomFindsAMemberComesBack()
        {
            Assert.That(Definition(ItemAuthoring.POTION).FindsTarget, Is.True);
            Assert.That(Definition(ItemAuthoring.TENT).FindsTarget, Is.False);
        }

        [Test]
        public void ThenANumberArgumentHoldsTheNumber()
        {
            Assert.That(Definition(ItemAuthoring.POTION).FirstArgument, Is.EqualTo(ItemAuthoring.HEAL_AMOUNT));
            Assert.That(Definition(HORN).SecondArgument, Is.EqualTo(COUNT));
        }

        [Test]
        public void ThenANameArgumentHoldsTheNamesHash()
        {
            long encounter = unchecked((long)Fnv1a64.Hash(ENCOUNTER));

            Assert.That(Definition(HORN).FirstArgument, Is.EqualTo(encounter));
        }

        [Test]
        public void ThenAnArgumentTheEffectReadsNothingFromIsZero()
        {
            Assert.That(Definition(ItemAuthoring.TENT).SecondArgument, Is.Zero);
        }

        [Test]
        public void ThenAYesIsOne()
        {
            Assert.That(Definition(ItemAuthoring.TENT).FirstArgument, Is.EqualTo(1));
        }

        [Test]
        public void ThenAnEffectsSoundComesBack()
        {
            ulong sound = m_Database.GetEffectSound(Fnv1a64.Hash(ItemAuthoring.HEAL));

            Assert.That(sound, Is.EqualTo(ItemAuthoring.HEAL_SOUND));
        }

        [Test]
        public void ThenAnEffectWithNoSoundAndOneNotDeclaredHaveNone()
        {
            ulong camp = m_Database.GetEffectSound(Fnv1a64.Hash(ItemAuthoring.CAMP));
            ulong fly  = m_Database.GetEffectSound(Fnv1a64.Hash("Fly"));

            Assert.That(camp, Is.Zero);
            Assert.That(fly, Is.Zero);
        }

        private ItemDefinition Definition(string item)
        {
            m_Database.TryGetDefinition(Fnv1a64.Hash(item), out ItemDefinition definition);

            return definition;
        }
    }
}
