using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Shops;

namespace RPGFramework.Core.Tests.Shops
{
    /// <summary>A spell at 50, the member in roster record 1 with room for 30 more in their stock, the one in record 0 for none.</summary>
    internal sealed class WhenAStockIsBoughtForAMember
    {
        private const ulong EMBER  = 0x7004;
        private const int   MEMBER = 1;

        private FakeGoodsProvider m_Spells;
        private ShopGame          m_Game;
        private IGoodsDefinition  m_Ember;

        [SetUp]
        public void SetUp()
        {
            m_Spells = new FakeGoodsProvider(GoodsSources.Spells, GoodsPurchase.MemberThenHowMany, new[] { 0, 30 });
            m_Game   = new ShopGame(m_Spells, new NullShopProvider());
            m_Ember  = new FakeGoodsDefinition(GoodsSources.Spells, EMBER, 50, 0);
        }

        [Test]
        public void ThenTheMostIsWhatTheMoneyBuys()
        {
            Assert.That(m_Game.Service.GetMostToBuy(ShopGame.SHOP, m_Ember, MEMBER), Is.EqualTo(20));
        }

        [Test]
        public void ThenThatManyAreTheirs()
        {
            m_Game.Service.Buy(ShopGame.SHOP, m_Ember, MEMBER, 12);

            Assert.That(m_Spells.GivenTo(MEMBER), Is.EqualTo(12));
            Assert.That(m_Game.Money.Money, Is.EqualTo(ShopGame.MONEY - 600));
        }
    }
}
