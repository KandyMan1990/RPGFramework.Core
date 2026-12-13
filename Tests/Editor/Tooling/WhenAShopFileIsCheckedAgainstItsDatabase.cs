using System;
using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Databases;
using Object = UnityEngine.Object;

namespace RPGFramework.Core.Tests.Tooling
{
    /// <summary>The usual shop database exported, its file then checked against it as the build check does.</summary>
    internal sealed class WhenAShopFileIsCheckedAgainstItsDatabase
    {
        private ShopDatabaseAsset m_Asset;
        private byte[]            m_File;

        [SetUp]
        public void SetUp()
        {
            m_Asset = ShopAuthoring.Usual();
            m_File  = ShopExport.Write(m_Asset);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenTheFileAsWrittenIsCurrent()
        {
            Assert.That(ShopExport.IsCurrent(m_File, m_Asset), Is.True);
        }

        [Test]
        public void ThenAWareAddedSinceMakesItStale()
        {
            ShopAuthoring.AddWare(m_Asset, ShopAuthoring.GENERAL_STORE_SHOP, GoodsSources.EQUIPMENT, EquipmentAuthoring.CHAIN_MAIL, Array.Empty<string>());

            Assert.That(ShopExport.IsCurrent(m_File, m_Asset), Is.False);
        }

        [Test]
        public void ThenATradeSoundChangedSinceMakesItStale()
        {
            ShopAuthoring.SetTradeSound(m_Asset, 0);

            Assert.That(ShopExport.IsCurrent(m_File, m_Asset), Is.False);
        }
    }
}
