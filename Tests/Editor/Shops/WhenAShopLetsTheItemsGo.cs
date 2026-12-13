using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Shops;

namespace RPGFramework.Core.Tests.Shops
{
    /// <summary>The items' provider loaded and let go, as the shop closes.</summary>
    internal sealed class WhenAShopLetsTheItemsGo
    {
        private ShopGame       m_Game;
        private IGoodsProvider m_Items;

        [SetUp]
        public void SetUp()
        {
            m_Game = new ShopGame();
            m_Game.Service.TryGetProvider(GoodsSources.Items, out m_Items);
            m_Items.LoadAsync().GetAwaiter().GetResult();
            m_Items.Unload();
        }

        [Test]
        public void ThenTheirDatabaseIsDisposedOf()
        {
            Assert.That(m_Game.ItemDatabase.Disposed, Is.True);
        }
    }
}
