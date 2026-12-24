using System;
using NUnit.Framework;
using Object = UnityEngine.Object;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Tooling;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>The usual spell database's Mend given both prices, Soothe left with neither.</summary>
    internal sealed class WhenASpellHasAPrice
    {
        private const uint PRICE      = 200;
        private const uint SELL_PRICE = 50;

        private SpellDatabaseAsset m_Asset;
        private ShopDatabaseAsset  m_Shops;
        private IGoodsDefinition   m_Mend;
        private IGoodsDefinition   m_Soothe;

        [SetUp]
        public void SetUp()
        {
            m_Asset = SpellAuthoring.Usual();
            m_Shops = ScriptableObject.CreateInstance<ShopDatabaseAsset>();

            SpellAuthoring.SetSpellPrices(m_Asset, SpellAuthoring.MEND_SPELL, PRICE, SELL_PRICE);
            ShopAuthoring.AddShop(m_Shops, "MagicShop", "Shops/MagicShop");

            byte[]         file     = SpellExport.Write(m_Asset, new EveryKey());
            ISpellDatabase database = SpellFile.Read(file);

            database.TryGetDefinition(Fnv1a64.Hash(SpellAuthoring.MEND), out SpellDefinition mend);
            database.TryGetDefinition(Fnv1a64.Hash(SpellAuthoring.SOOTHE), out SpellDefinition soothe);

            m_Mend   = mend;
            m_Soothe = soothe;
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
            Object.DestroyImmediate(m_Shops);
        }

        [Test]
        public void ThenItsPricesComeBack()
        {
            Assert.That(new[] { m_Mend.Price, m_Mend.SellPrice }, Is.EqualTo(new[] { PRICE, SELL_PRICE }));
        }

        [Test]
        public void ThenOneWithNoPricesHoldsNone()
        {
            Assert.That(new[] { m_Soothe.Price, m_Soothe.SellPrice }, Is.EqualTo(new[] { 0u, 0u }));
        }

        [Test]
        public void ThenAShopReadsItAsASpell()
        {
            ulong mend    = Fnv1a64.Hash(SpellAuthoring.MEND);
            ulong nameKey = Fnv1a64.Hash(SpellAuthoring.MEND_NAME);

            Assert.That(new[] { m_Mend.Source, m_Mend.Name, m_Mend.NameKey }, Is.EqualTo(new[] { GoodsSources.Spells, mend, nameKey }));
        }

        [Test]
        public void ThenAShopCanSellIt()
        {
            ShopAuthoring.AddWare(m_Shops, 0, GoodsSources.SPELLS, SpellAuthoring.MEND, Array.Empty<string>());

            Assert.That(Problems(), Is.Empty);
        }

        [Test]
        public void ThenAShopCannotSellOneWithNone()
        {
            ShopAuthoring.AddWare(m_Shops, 0, GoodsSources.SPELLS, SpellAuthoring.SOOTHE, Array.Empty<string>());

            Assert.That(Problems(), Is.EqualTo(new[] { "MagicShop sells Spells/Soothe, which has no price" }));
        }

        private string[] Problems()
        {
            IGoodsNames[] goods = { new SpellGoodsNames(m_Asset.Spells) };

            return ShopExport.Problems(m_Shops, goods, Array.Empty<string>(), new Tooling.EveryKey());
        }
    }
}
