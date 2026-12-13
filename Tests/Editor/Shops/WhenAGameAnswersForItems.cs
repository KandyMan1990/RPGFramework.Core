using System.Text.RegularExpressions;
using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Shops;
using UnityEngine;
using UnityEngine.TestTools;

namespace RPGFramework.Core.Tests.Shops
{
    /// <summary>A game's own goods named Items, as Core's are.</summary>
    internal sealed class WhenAGameAnswersForItems
    {
        private FakeGoodsProvider m_Games;

        [SetUp]
        public void SetUp()
        {
            m_Games = new FakeGoodsProvider(GoodsSources.Items, GoodsPurchase.HowMany, new[] { 1 });
        }

        [Test]
        public void ThenAWarningSaysSo()
        {
            LogAssert.Expect(LogType.Warning, new Regex("under the name of Core's items or equipment"));

            ShopGame game = new ShopGame(m_Games, new NullShopProvider());
        }

        [Test]
        public void ThenCoresAnswerFirst()
        {
            ShopGame game = new ShopGame(m_Games, new NullShopProvider());

            game.Service.Buy(ShopGame.SHOP, game.Potion, -1, 1);

            Assert.That(game.Items.GetItemCount(ShopGame.POTION), Is.EqualTo(1));
            Assert.That(m_Games.GivenTo(-1), Is.Zero);
        }
    }
}
