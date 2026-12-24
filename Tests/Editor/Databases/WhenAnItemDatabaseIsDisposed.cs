using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Tooling;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>The usual database read, its Recovery icon made, then disposed of.</summary>
    internal sealed class WhenAnItemDatabaseIsDisposed
    {
        private Sprite            m_Icon;
        private ItemDatabaseAsset m_Asset;
        private Sprite            m_Made;
        private Texture2D         m_MadeTexture;

        [SetUp]
        public void SetUp()
        {
            m_Icon  = ItemAuthoring.Icon();
            m_Asset = ItemAuthoring.Usual(m_Icon);

            byte[]        file     = ItemExport.Write(m_Asset, new FakeIconEncoder(1), new EveryKey());
            IItemDatabase database = ItemFile.Read(file);
            ulong         recovery = Fnv1a64.Hash(ItemAuthoring.RECOVERY);

            m_Made        = database.GetKindIcon(recovery);
            m_MadeTexture = m_Made.texture;

            database.Dispose();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
            ItemAuthoring.Destroy(m_Icon);
        }

        [Test]
        public void ThenTheIconsItMadeAreDestroyed()
        {
            Assert.That(m_Made == null, Is.True);
        }

        [Test]
        public void ThenTheirTexturesAreDestroyed()
        {
            Assert.That(m_MadeTexture == null, Is.True);
        }
    }
}
