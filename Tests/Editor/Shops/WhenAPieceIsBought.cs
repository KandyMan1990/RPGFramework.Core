using NUnit.Framework;

namespace RPGFramework.Core.Tests.Shops
{
    /// <summary>A Sword bought.</summary>
    internal sealed class WhenAPieceIsBought
    {
        private ShopGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new ShopGame();

            m_Game.Service.Buy(ShopGame.SHOP, m_Game.Sword, -1, 1);
        }

        [Test]
        public void ThenItIsInTheEquipmentInventory()
        {
            Assert.That(m_Game.Equipment.GetItemCount(ShopGame.SWORD), Is.EqualTo(1));
        }

        [Test]
        public void ThenItIsNotAmongTheItems()
        {
            Assert.That(m_Game.Items.GetItemCount(ShopGame.SWORD), Is.Zero);
        }
    }
}
