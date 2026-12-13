using NUnit.Framework;

namespace RPGFramework.Core.Tests.Shops
{
    /// <summary>9,980 money of at most 9,999, and a Potion sold for 40.</summary>
    internal sealed class WhenTheMoneyIsNearItsMaximum
    {
        private ShopGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new ShopGame();

            m_Game.Money.AddMoney(8980);
            m_Game.Items.AddItem(ShopGame.POTION, 1);
        }

        [Test]
        public void ThenASaleStopsAtIt()
        {
            m_Game.Service.Sell(ShopGame.SHOP, m_Game.Potion, 1);

            Assert.That(m_Game.Money.Money, Is.EqualTo(ShopGame.MONEY_MAXIMUM));
        }
    }
}
