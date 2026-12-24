using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Tooling;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>The usual database exported, its Recovery kind's icon 4 × 2, point filtered, 16 pixels to the unit.</summary>
    internal sealed class WhenAKindsIconIsAskedFor
    {
        private Sprite            m_Icon;
        private ItemDatabaseAsset m_Asset;
        private IItemDatabase     m_Database;
        private ulong             m_Recovery;

        [SetUp]
        public void SetUp()
        {
            m_Icon  = ItemAuthoring.Icon();
            m_Asset = ItemAuthoring.Usual(m_Icon);

            byte[] file = ItemExport.Write(m_Asset, new FakeIconEncoder(1), new EveryKey());

            m_Database = ItemFile.Read(file);
            m_Recovery = Fnv1a64.Hash(ItemAuthoring.RECOVERY);
        }

        [TearDown]
        public void TearDown()
        {
            m_Database.Dispose();
            Object.DestroyImmediate(m_Asset);
            ItemAuthoring.Destroy(m_Icon);
        }

        [Test]
        public void ThenItIsTheIconsSize()
        {
            Sprite  icon = m_Database.GetKindIcon(m_Recovery);
            Vector2 size = new Vector2(4f, 2f);

            Assert.That(icon.rect.size, Is.EqualTo(size));
        }

        [Test]
        public void ThenItKeepsTheIconsFilterMode()
        {
            Sprite icon = m_Database.GetKindIcon(m_Recovery);

            Assert.That(icon.texture.filterMode, Is.EqualTo(FilterMode.Point));
        }

        [Test]
        public void ThenItKeepsTheIconsPixelsPerUnit()
        {
            Sprite icon = m_Database.GetKindIcon(m_Recovery);

            Assert.That(icon.pixelsPerUnit, Is.EqualTo(16f));
        }

        [Test]
        public void ThenItIsMadeOnce()
        {
            Sprite first  = m_Database.GetKindIcon(m_Recovery);
            Sprite second = m_Database.GetKindIcon(m_Recovery);

            Assert.That(second, Is.SameAs(first));
        }

        [Test]
        public void ThenAKindWithNoIconHasNone()
        {
            ulong  key  = Fnv1a64.Hash(ItemAuthoring.KEY_KIND);
            Sprite icon = m_Database.GetKindIcon(key);

            Assert.That(icon == null, Is.True);
        }

        [Test]
        public void ThenAKindTheDatabaseDoesNotDeclareHasNone()
        {
            ulong  weapon = Fnv1a64.Hash("Weapon");
            Sprite icon   = m_Database.GetKindIcon(weapon);

            Assert.That(icon == null, Is.True);
        }
    }
}
