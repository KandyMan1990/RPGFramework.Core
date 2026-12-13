using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Shops;

namespace RPGFramework.Core.Tests.Shops
{
    /// <summary>Among the items a Key, a slot emptied since, then Potions; no equipment.</summary>
    internal sealed class WhenWhatIsCarriedIsAskedFor
    {
        private ShopGame m_Game;

        [SetUp]
        public void SetUp()
        {
            m_Game = new ShopGame();

            m_Game.Items.AddItem(ShopGame.KEY, 1);
            m_Game.Items.AddItem(ShopGame.SWORD, 1);
            m_Game.Items.AddItem(ShopGame.POTION, 3);
            m_Game.Items.AddItem(ShopGame.SWORD, -1);
        }

        [Test]
        public void ThenEachSlotHoldingSomethingIsListedInOrder()
        {
            Assert.That(Carried(GoodsSources.Items), Is.EqualTo(new[] { ShopGame.KEY, ShopGame.POTION }));
        }

        [Test]
        public void ThenAnEmptyInventoryHasNone()
        {
            Assert.That(Carried(GoodsSources.Equipment), Is.Empty);
        }

        private ulong[] Carried(ulong source)
        {
            m_Game.Service.TryGetProvider(source, out IGoodsProvider provider);

            return provider.GetCarried();
        }
    }
}
