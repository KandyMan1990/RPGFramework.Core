using NUnit.Framework;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Databases;
using UnityEngine;

namespace RPGFramework.Core.Tests.Tooling
{
    /// <summary>The usual equipment database exported, its file then checked against it as the build check does.</summary>
    internal sealed class WhenAnEquipmentFileIsCheckedAgainstItsDatabase
    {
        private Sprite                 m_Icon;
        private EquipmentDatabaseAsset m_Asset;
        private FakeIconEncoder        m_Icons;
        private byte[]                 m_File;

        [SetUp]
        public void SetUp()
        {
            m_Icon  = ItemAuthoring.Icon();
            m_Asset = EquipmentAuthoring.Usual(m_Icon);
            m_Icons = new FakeIconEncoder(1);
            m_File  = EquipmentExport.Write(m_Asset, m_Icons, new EveryKey());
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
            bool current = EquipmentExport.IsCurrent(m_File, m_Asset, m_Icons, new EveryKey());

            Assert.That(current, Is.True);
        }

        [Test]
        public void ThenAWearerChangedSinceMakesItStale()
        {
            EquipmentAuthoring.SetWornBy(m_Asset, EquipmentAuthoring.IRON_SWORD_PIECE, new[] { EquipmentAuthoring.MAGE });

            bool current = EquipmentExport.IsCurrent(m_File, m_Asset, m_Icons, new EveryKey());

            Assert.That(current, Is.False);
        }

        [Test]
        public void ThenASlotsKindsChangedSinceMakesItStale()
        {
            EquipmentAuthoring.SetSlotKinds(m_Asset, EquipmentAuthoring.WEAPON_SLOT, new[] { EquipmentAuthoring.SWORD });

            bool current = EquipmentExport.IsCurrent(m_File, m_Asset, m_Icons, new EveryKey());

            Assert.That(current, Is.False);
        }

        [Test]
        public void ThenAnIconChangedSinceMakesItStale()
        {
            FakeIconEncoder changed = new FakeIconEncoder(2);

            bool current = EquipmentExport.IsCurrent(m_File, m_Asset, changed, new EveryKey());

            Assert.That(current, Is.False);
        }
    }
}
