using NUnit.Framework;

namespace RPGFramework.Core.Tests.Shops
{
    /// <summary>97 Potions carried, the party able to pay for ten more.</summary>
    internal sealed class WhenThereIsRoomForAFew
    {
        private ShopGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new ShopGame();

            m_Game.Items.AddItem(ShopGame.POTION, 97);
        }

        [Test]
        public void ThenTheMostIsTheRoom()
        {
            Assert.That(m_Game.Service.GetMostToBuy(ShopGame.SHOP, m_Game.Potion, -1), Is.EqualTo(ShopGame.COUNT_MAXIMUM - 97));
        }
    }
}
