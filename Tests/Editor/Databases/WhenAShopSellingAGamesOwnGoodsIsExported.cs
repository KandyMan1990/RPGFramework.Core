using System;
using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Hashing;
using Object = UnityEngine.Object;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>The usual Armoury selling a game's Fire Rune too, a kind of goods Core does not know, exported and read back.</summary>
    internal sealed class WhenAShopSellingAGamesOwnGoodsIsExported
    {
        private const string RUNES = "Runes";
        private const string FIRE    = "Fire";

        private const int FIRE_WARE = 3;

        private ShopDatabaseAsset m_Asset;
        private ShopDefinition    m_Armoury;

        [SetUp]
        public void SetUp()
        {
            m_Asset = ShopAuthoring.Usual();

            ShopAuthoring.AddWare(m_Asset, ShopAuthoring.ARMOURY_SHOP, RUNES, FIRE, Array.Empty<string>());

            byte[]        file     = ShopExport.Write(m_Asset);
            IShopDatabase database = ShopFile.Read(file);

            database.TryGetDefinition(Fnv1a64.Hash(ShopAuthoring.ARMOURY), out m_Armoury);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenItsSourceComesBack()
        {
            Assert.That(m_Armoury.Wares[FIRE_WARE].Source, Is.EqualTo(Fnv1a64.Hash(RUNES)));
        }

        [Test]
        public void ThenItsNameComesBack()
        {
            Assert.That(m_Armoury.Wares[FIRE_WARE].Goods, Is.EqualTo(Fnv1a64.Hash(FIRE)));
        }
    }
}
