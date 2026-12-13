using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Shops;

namespace RPGFramework.Core.Tests.Shops
{
    /// <summary>A spell at 200, which the member in roster record 0 can learn and the one in record 1 knows.</summary>
    internal sealed class WhenGoodsAreBoughtForAMember
    {
        private const ulong MEND    = 0x7003;
        private const int   LEARNER = 0;
        private const int   KNOWER  = 1;

        private FakeGoodsProvider m_Spells;
        private ShopGame          m_Game;
        private IGoodsDefinition  m_Mend;

        [SetUp]
        public void SetUp()
        {
            m_Spells = new FakeGoodsProvider(GoodsSources.Spells, GoodsPurchase.Member, new[] { 1, 0 });
            m_Game   = new ShopGame(m_Spells, new NullShopProvider());
            m_Mend   = new FakeGoodsDefinition(GoodsSources.Spells, MEND, 200, 0);
        }

        [Test]
        public void ThenThatMemberHasThem()
        {
            m_Game.Service.Buy(ShopGame.SHOP, m_Mend, LEARNER, 1);

            Assert.That(new[] { m_Spells.GivenTo(LEARNER), m_Spells.GivenTo(KNOWER) }, Is.EqualTo(new[] { 1, 0 }));
        }

        [Test]
        public void ThenAMemberWithNoRoomCannotBuyThem()
        {
            bool bought = m_Game.Service.Buy(ShopGame.SHOP, m_Mend, KNOWER, 1);

            Assert.That(bought, Is.False);
            Assert.That(m_Game.Money.Money, Is.EqualTo(ShopGame.MONEY));
        }
    }
}
