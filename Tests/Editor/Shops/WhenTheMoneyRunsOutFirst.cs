using NUnit.Framework;

namespace RPGFramework.Core.Tests.Shops
{
    /// <summary>1,000 money, which pays for ten Potions, and room for 99.</summary>
    internal sealed class WhenTheMoneyRunsOutFirst
    {
        private ShopGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new ShopGame();
        }

        [Test]
        public void ThenTheMostIsWhatItBuys()
        {
            Assert.That(m_Game.Service.GetMostToBuy(ShopGame.SHOP, m_Game.Potion, -1), Is.EqualTo(10));
        }

        [Test]
        public void ThenAskingForOneMoreBuysNone()
        {
            bool bought = m_Game.Service.Buy(ShopGame.SHOP, m_Game.Potion, -1, 11);

            Assert.That(bought, Is.False);
            Assert.That(m_Game.Items.GetItemCount(ShopGame.POTION), Is.Zero);
        }
    }
}
