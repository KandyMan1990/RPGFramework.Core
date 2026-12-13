using NUnit.Framework;

namespace RPGFramework.Core.Tests.Shops
{
    /// <summary>The party's only Sword worn, so out of the equipment inventory.</summary>
    internal sealed class WhenAPieceIsWorn
    {
        private ShopGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new ShopGame();

            m_Game.Equipment.AddItem(ShopGame.SWORD, 1);
            m_Game.Equipment.AddItem(ShopGame.SWORD, -1);
        }

        [Test]
        public void ThenItCannotBeSold()
        {
            Assert.That(m_Game.Service.GetMostToSell(ShopGame.SHOP, m_Game.Sword), Is.Zero);
        }
    }
}
