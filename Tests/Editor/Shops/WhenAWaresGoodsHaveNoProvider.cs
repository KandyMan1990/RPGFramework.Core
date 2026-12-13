using System.Text.RegularExpressions;
using NUnit.Framework;
using RPGFramework.Core.Databases;
using UnityEngine;
using UnityEngine.TestTools;

namespace RPGFramework.Core.Tests.Shops
{
    /// <summary>A spell in a shop of a game that has no provider for spells.</summary>
    internal sealed class WhenAWaresGoodsHaveNoProvider
    {
        private ShopGame         m_Game;
        private IGoodsDefinition m_Mend;

        [SetUp]
        public void SetUp()
        {
            m_Game = new ShopGame();
            m_Mend = new FakeGoodsDefinition(GoodsSources.Spells, 0x7003, 200, 50);
        }

        [Test]
        public void ThenAWarningNamesThem()
        {
            LogAssert.Expect(LogType.Warning, new Regex("A shop names goods, Spells, with no IGoodsProvider"));

            m_Game.Service.TryGetProvider(GoodsSources.Spells, out _);
        }

        [Test]
        public void ThenTheyAreNotFound()
        {
            Assert.That(m_Game.Service.TryGetProvider(GoodsSources.Spells, out _), Is.False);
        }

        [Test]
        public void ThenNoneCanBeTraded()
        {
            int bought = m_Game.Service.GetMostToBuy(ShopGame.SHOP, m_Mend, 0);
            int sold   = m_Game.Service.GetMostToSell(ShopGame.SHOP, m_Mend);

            Assert.That(new[] { bought, sold }, Is.EqualTo(new[] { 0, 0 }));
        }
    }
}
