using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Databases;

namespace RPGFramework.Core.Tests.Tooling
{
    /// <summary>
    /// A ware's picker over a game's Runes and Charms, then Core's spells, equipment and items, found in that order;
    /// a Key among the items priced 0.
    /// </summary>
    internal sealed class WhenWaresAreOffered
    {
        private IGoodsNames[] m_Goods;
        private WareChoices   m_Choices;

        [SetUp]
        public void SetUp()
        {
            m_Goods = new IGoodsNames[]
            {
                new FakeGoodsNames("Runes", new[] { "Fire" }, new[] { 600u }),
                new FakeGoodsNames("Charms", new[] { "Locket" }, new[] { 900u }),
                new FakeGoodsNames(GoodsSources.SPELLS, new[] { "Mend" }, new[] { 200u }),
                new FakeGoodsNames(GoodsSources.EQUIPMENT, new[] { "IronSword" }, new[] { 300u }),
                new FakeGoodsNames(GoodsSources.ITEMS, new[] { "Key", "Potion" }, new[] { 0u, 100u })
            };

            ProjectGoods.Sort(m_Goods);

            m_Choices = new WareChoices(m_Goods, true);
        }

        [Test]
        public void ThenWhatHasNoPriceIsLeftOut()
        {
            Assert.That(m_Choices.Labels, Has.None.EqualTo("Items/Key"));
        }

        [Test]
        public void ThenItemsThenPiecesThenSpellsComeBeforeAGamesOwn()
        {
            Assert.That(m_Choices.Labels, Is.EqualTo(new[] { "Items/Potion", "Equipment/IronSword", "Spells/Mend", "Charms/Locket", "Runes/Fire" }));
        }

        [Test]
        public void ThenAChoiceIsItsGoodsAndItsName()
        {
            int chosen = m_Choices.Labels.IndexOf("Runes/Fire");

            Assert.That(new[] { m_Choices.SourceOf(chosen), m_Choices.NameOf(chosen) }, Is.EqualTo(new[] { "Runes", "Fire" }));
        }
    }
}
