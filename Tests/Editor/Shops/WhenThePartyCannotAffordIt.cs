using NUnit.Framework;

namespace RPGFramework.Core.Tests.Shops
{
    /// <summary>A Sword asked for with 299 money, one short of its price.</summary>
    internal sealed class WhenThePartyCannotAffordIt
    {
        private ShopGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new ShopGame();

            m_Game.Money.AddMoney(-701);
        }

        [Test]
        public void ThenNoneCanBeBought()
        {
            Assert.That(m_Game.Service.GetMostToBuy(ShopGame.SHOP, m_Game.Sword, -1), Is.Zero);
        }

        [Test]
        public void ThenNothingChanges()
        {
            bool bought = m_Game.Service.Buy(ShopGame.SHOP, m_Game.Sword, -1, 1);

            Assert.That(bought, Is.False);
            Assert.That(m_Game.Money.Money, Is.EqualTo(299));
            Assert.That(m_Game.Equipment.GetItemCount(ShopGame.SWORD), Is.Zero);
        }
    }
}
