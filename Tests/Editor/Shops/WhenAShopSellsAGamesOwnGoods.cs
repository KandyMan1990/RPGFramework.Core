using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Shops;

namespace RPGFramework.Core.Tests.Shops
{
    /// <summary>A game's Runes, bought for no one, with room for two more: Fire, at 150.</summary>
    internal sealed class WhenAShopSellsAGamesOwnGoods
    {
        private const ulong RUNES = 0x7001;
        private const ulong FIRE  = 0x7002;

        private FakeGoodsProvider m_Runes;
        private ShopGame          m_Game;
        private IGoodsDefinition  m_Fire;

        [SetUp]
        public void SetUp()
        {
            m_Runes = new FakeGoodsProvider(RUNES, GoodsPurchase.HowMany, new[] { 2 });
            m_Game  = new ShopGame(m_Runes, new NullShopProvider());
            m_Fire  = new FakeGoodsDefinition(RUNES, FIRE, 150, 0);
        }

        [Test]
        public void ThenItCostsWhatTheGameSays()
        {
            Assert.That(m_Game.Service.GetPrice(ShopGame.SHOP, m_Fire), Is.EqualTo(150));
        }

        [Test]
        public void ThenBuyingItGivesItToTheGame()
        {
            bool bought = m_Game.Service.Buy(ShopGame.SHOP, m_Fire, -1, 2);

            Assert.That(bought, Is.True);
            Assert.That(m_Runes.GivenTo(-1), Is.EqualTo(2));
            Assert.That(m_Game.Money.Money, Is.EqualTo(ShopGame.MONEY - 300));
        }

        [Test]
        public void ThenItsRoomIsTheMost()
        {
            Assert.That(m_Game.Service.GetMostToBuy(ShopGame.SHOP, m_Fire, -1), Is.EqualTo(2));
        }

        [Test]
        public void ThenSellListsItAfterTheItemsAndTheEquipment()
        {
            IGoodsProvider last = m_Game.Service.Providers[2];

            Assert.That(m_Game.Service.Providers.Count, Is.EqualTo(3));
            Assert.That(last, Is.SameAs(m_Runes));
        }
    }
}
