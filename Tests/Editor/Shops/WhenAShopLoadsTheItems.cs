using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Shops;
using RPGFramework.Core.Tests.Store;

namespace RPGFramework.Core.Tests.Shops
{
    /// <summary>The items' provider loaded, as a shop selling a Potion opens.</summary>
    internal sealed class WhenAShopLoadsTheItems
    {
        private ShopGame       m_Game;
        private IGoodsProvider m_Items;

        [SetUp]
        public void SetUp()
        {
            m_Game = new ShopGame();
            m_Game.Service.TryGetProvider(GoodsSources.Items, out m_Items);
            m_Items.LoadAsync().GetAwaiter().GetResult();
        }

        [Test]
        public void ThenWhatAWareIsIsFound()
        {
            bool found = m_Items.TryGetDefinition(ShopGame.POTION, out IGoodsDefinition potion);

            Assert.That(found, Is.True);
            Assert.That(potion, Is.SameAs(m_Game.Potion));
        }

        [Test]
        public void ThenOneTheGameDoesNotHaveIsNot()
        {
            Assert.That(m_Items.TryGetDefinition(ShopGame.SWORD, out _), Is.False);
        }

        [Test]
        public void ThenTheirSheetIsNamed()
        {
            Assert.That(m_Items.SheetNames, Is.EqualTo(new[] { FakeItemDatabase.SHEET }));
        }
    }
}
