using NUnit.Framework;

namespace RPGFramework.Core.Tests.Shops
{
    /// <summary>All three of the Potions carried sold.</summary>
    internal sealed class WhenAllOfItIsSold
    {
        private ShopGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new ShopGame();

            m_Game.Items.AddItem(ShopGame.POTION, 3);
            m_Game.Service.Sell(ShopGame.SHOP, m_Game.Potion, 3);
        }

        [Test]
        public void ThenItsSlotIsEmpty()
        {
            Assert.That(m_Game.Items.GetSlotItem(0), Is.Zero);
        }
    }
}
