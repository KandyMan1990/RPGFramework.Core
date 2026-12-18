using System;
using NUnit.Framework;
using RPGFramework.Core.Databases;

namespace RPGFramework.Core.Tests.Shops
{
    /// <summary>Spells asked for in a game that has no provider for them.</summary>
    internal sealed class WhenAWaresGoodsHaveNoProvider
    {
        private ShopGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new ShopGame();
        }

        [Test]
        public void ThenTheEditorThrows()
        {
            Assert.Throws<InvalidOperationException>(() => m_Game.Service.GetProvider(GoodsSources.Spells));
        }
    }
}
