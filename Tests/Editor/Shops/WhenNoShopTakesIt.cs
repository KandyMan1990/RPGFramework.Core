using NUnit.Framework;

namespace RPGFramework.Core.Tests.Shops
{
    /// <summary>A Key carried, which has no sell price.</summary>
    internal sealed class WhenNoShopTakesIt
    {
        private ShopGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new ShopGame();

            m_Game.Items.AddItem(ShopGame.KEY, 1);
        }

        [Test]
        public void ThenNoneCanBeSold()
        {
            Assert.That(m_Game.Service.GetMostToSell(ShopGame.SHOP, m_Game.Key), Is.Zero);
        }

        [Test]
        public void ThenItIsKept()
        {
            bool sold = m_Game.Service.Sell(ShopGame.SHOP, m_Game.Key, 1);

            Assert.That(sold, Is.False);
            Assert.That(m_Game.Items.GetItemCount(ShopGame.KEY), Is.EqualTo(1));
        }

        [Test]
        public void ThenNoneCanBeBoughtEither()
        {
            Assert.That(m_Game.Service.GetMostToBuy(ShopGame.SHOP, m_Game.Key, -1), Is.Zero);
        }
    }
}
