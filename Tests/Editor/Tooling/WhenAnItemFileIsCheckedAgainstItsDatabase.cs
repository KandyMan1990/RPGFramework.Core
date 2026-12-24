using System;
using NUnit.Framework;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Databases;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RPGFramework.Core.Tests.Tooling
{
    /// <summary>The usual database exported, its file then checked against it as the build check does.</summary>
    internal sealed class WhenAnItemFileIsCheckedAgainstItsDatabase
    {
        private Sprite            m_Icon;
        private ItemDatabaseAsset m_Asset;
        private FakeIconEncoder   m_Icons;
        private byte[]            m_File;

        [SetUp]
        public void SetUp()
        {
            m_Icon  = ItemAuthoring.Icon();
            m_Asset = ItemAuthoring.Usual(m_Icon);
            m_Icons = new FakeIconEncoder(1);
            m_File  = ItemExport.Write(m_Asset, m_Icons, new EveryKey());
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
            ItemAuthoring.Destroy(m_Icon);
        }

        [Test]
        public void ThenTheFileAsWrittenIsCurrent()
        {
            bool current = ItemExport.IsCurrent(m_File, m_Asset, m_Icons, new EveryKey());

            Assert.That(current, Is.True);
        }

        [Test]
        public void ThenAnItemRenamedSinceMakesItStale()
        {
            ItemAuthoring.SetItemText(m_Asset, 1, ItemEntry.NAME, "Cottage");

            bool current = ItemExport.IsCurrent(m_File, m_Asset, m_Icons, new EveryKey());

            Assert.That(current, Is.False);
        }

        [Test]
        public void ThenAnItemOfAnotherKindSinceMakesItStale()
        {
            ItemAuthoring.SetItemText(m_Asset, 0, ItemEntry.KIND, ItemAuthoring.KEY_KIND);

            bool current = ItemExport.IsCurrent(m_File, m_Asset, m_Icons, new EveryKey());

            Assert.That(current, Is.False);
        }

        [Test]
        public void ThenAnIconChangedSinceMakesItStale()
        {
            FakeIconEncoder changed = new FakeIconEncoder(2);

            bool current = ItemExport.IsCurrent(m_File, m_Asset, changed, new EveryKey());

            Assert.That(current, Is.False);
        }

        [Test]
        public void ThenAFileOfAnotherVersionIsStale()
        {
            m_File[0]++;

            bool current = ItemExport.IsCurrent(m_File, m_Asset, m_Icons, new EveryKey());

            Assert.That(current, Is.False);
        }

        [Test]
        public void ThenAFileCutShortIsStale()
        {
            byte[] cut = new byte[10];

            Array.Copy(m_File, cut, cut.Length);

            bool current = ItemExport.IsCurrent(cut, m_Asset, m_Icons, new EveryKey());

            Assert.That(current, Is.False);
        }
    }
}
