using NUnit.Framework;
using RPGFramework.Core.Shops;

namespace RPGFramework.Core.Tests.Shops
{
    /// <summary>A game whose shops ask and give what it says, in place of the 100 and 40 of a Potion.</summary>
    internal sealed class WhenTheGameChangesPrices
    {
        [Test]
        public void ThenTheShopChargesItsPrice()
        {
            ShopGame game = Game(50, 20);

            game.Service.Buy(ShopGame.SHOP, game.Potion, -1, 2);

            Assert.That(game.Money.Money, Is.EqualTo(ShopGame.MONEY - 100));
        }

        [Test]
        public void ThenTheShopPaysItsPrice()
        {
            ShopGame game = Game(50, 20);

            game.Items.AddItem(ShopGame.POTION, 1);
            game.Service.Sell(ShopGame.SHOP, game.Potion, 1);

            Assert.That(game.Money.Money, Is.EqualTo(ShopGame.MONEY + 20));
        }

        [Test]
        public void ThenNothingCostsLessThanOne()
        {
            ShopGame game = Game(0, 0);

            Assert.That(game.Service.GetPrice(ShopGame.SHOP, game.Potion), Is.EqualTo(1));
        }

        [Test]
        public void ThenAShopGivingNothingTakesNone()
        {
            ShopGame game = Game(50, 0);

            game.Items.AddItem(ShopGame.POTION, 1);

            Assert.That(game.Service.GetMostToSell(ShopGame.SHOP, game.Potion), Is.Zero);
        }

        [Test]
        public void ThenWhatNoShopTradesStaysSo()
        {
            ShopGame game = Game(50, 20);

            uint price     = game.Service.GetPrice(ShopGame.SHOP, game.Key);
            uint sellPrice = game.Service.GetSellPrice(ShopGame.SHOP, game.Key);

            Assert.That(new[] { price, sellPrice }, Is.EqualTo(new[] { 0u, 0u }));
        }

        private static ShopGame Game(uint price, uint sellPrice) => new ShopGame(new NullGoodsProviderDatabase(), new FakeShopProvider(price, sellPrice));
    }
}
