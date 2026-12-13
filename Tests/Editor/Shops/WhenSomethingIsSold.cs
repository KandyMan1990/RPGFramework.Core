using NUnit.Framework;

namespace RPGFramework.Core.Tests.Shops
{
    /// <summary>Two of five Potions sold.</summary>
    internal sealed class WhenSomethingIsSold
    {
        private ShopGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new ShopGame();

            m_Game.Items.AddItem(ShopGame.POTION, 5);
            m_Game.Service.Sell(ShopGame.SHOP, m_Game.Potion, 2);
        }

        [Test]
        public void ThenItsSellPriceIsAdded()
        {
            Assert.That(m_Game.Money.Money, Is.EqualTo(ShopGame.MONEY + 2 * ShopGame.POTION_SELL_PRICE));
        }

        [Test]
        public void ThenTheyAreGone()
        {
            Assert.That(m_Game.Items.GetItemCount(ShopGame.POTION), Is.EqualTo(3));
        }

        [Test]
        public void ThenMoreThanAreLeftCannotBeSold()
        {
            Assert.That(m_Game.Service.Sell(ShopGame.SHOP, m_Game.Potion, 4), Is.False);
        }
    }
}
