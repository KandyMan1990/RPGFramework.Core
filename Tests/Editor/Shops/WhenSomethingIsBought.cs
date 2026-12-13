using NUnit.Framework;

namespace RPGFramework.Core.Tests.Shops
{
    /// <summary>Three Potions bought.</summary>
    internal sealed class WhenSomethingIsBought
    {
        private ShopGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new ShopGame();

            m_Game.Service.Buy(ShopGame.SHOP, m_Game.Potion, -1, 3);
        }

        [Test]
        public void ThenItsTotalIsTaken()
        {
            Assert.That(m_Game.Money.Money, Is.EqualTo(ShopGame.MONEY - 3 * ShopGame.POTION_PRICE));
        }

        [Test]
        public void ThenThePartyCarriesThem()
        {
            Assert.That(m_Game.Items.GetItemCount(ShopGame.POTION), Is.EqualTo(3));
        }
    }
}
