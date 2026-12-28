using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Databases;

namespace RPGFramework.Core.Tests.Tooling
{
    /// <summary>A picker of goods that need no price, as what an enemy drops is, over a Key priced 0 and a Potion.</summary>
    internal sealed class WhenGoodsAreOfferedWhateverTheirPrice
    {
        private WareChoices m_Choices;

        [SetUp]
        public void SetUp()
        {
            IGoodsNames[] goods =
            {
                new FakeGoodsNames(GoodsSources.ITEMS, new[] { "Key", "Potion" }, new[] { 0u, 100u })
            };

            m_Choices = new WareChoices(goods, false);
        }

        [Test]
        public void ThenWhatHasNoPriceIsThere()
        {
            Assert.That(m_Choices.Labels, Is.EqualTo(new[] { "Items/Key", "Items/Potion" }));
        }

        [Test]
        public void ThenAChoiceIsItsGoodsAndItsName()
        {
            Assert.That(new[] { m_Choices.SourceOf(0), m_Choices.NameOf(0) }, Is.EqualTo(new[] { "Items", "Key" }));
        }
    }
}
