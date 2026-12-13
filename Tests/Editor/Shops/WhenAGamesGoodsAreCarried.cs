using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Shops;

namespace RPGFramework.Core.Tests.Shops
{
    /// <summary>Two Fire Runes carried, numbered apart by the game as one has grown: they sell for 75 and for 3,000.</summary>
    internal sealed class WhenAGamesGoodsAreCarried
    {
        private const ulong RUNES      = 0x7001;
        private const ulong NEW_FIRE   = 1;
        private const ulong GROWN_FIRE = 2;

        private FakeGoodsProvider m_Runes;
        private ShopGame          m_Game;
        private IGoodsDefinition  m_NewFire;
        private IGoodsDefinition  m_GrownFire;

        [SetUp]
        public void SetUp()
        {
            m_Runes     = new FakeGoodsProvider(RUNES, GoodsPurchase.HowMany, new[] { 0 });
            m_Game      = new ShopGame(m_Runes, new NullShopProvider());
            m_NewFire   = new FakeGoodsDefinition(RUNES, NEW_FIRE, 150, 75);
            m_GrownFire = new FakeGoodsDefinition(RUNES, GROWN_FIRE, 150, 3000);

            m_Runes.Carry(NEW_FIRE, 1);
            m_Runes.Carry(GROWN_FIRE, 1);
        }

        [Test]
        public void ThenTheyCanBeSold()
        {
            Assert.That(m_Game.Service.GetMostToSell(ShopGame.SHOP, m_NewFire), Is.EqualTo(1));
        }

        [Test]
        public void ThenEachSellsAtItsOwnPrice()
        {
            m_Game.Service.Sell(ShopGame.SHOP, m_GrownFire, 1);

            Assert.That(m_Game.Money.Money, Is.EqualTo(ShopGame.MONEY + 3000));
        }

        [Test]
        public void ThenOnlyTheOneSoldIsGone()
        {
            m_Game.Service.Sell(ShopGame.SHOP, m_GrownFire, 1);

            int newLeft   = m_Game.Service.GetMostToSell(ShopGame.SHOP, m_NewFire);
            int grownLeft = m_Game.Service.GetMostToSell(ShopGame.SHOP, m_GrownFire);

            Assert.That(new[] { newLeft, grownLeft }, Is.EqualTo(new[] { 1, 0 }));
        }
    }
}
