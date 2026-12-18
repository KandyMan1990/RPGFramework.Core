using NUnit.Framework;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Databases;
using UnityEngine;

namespace RPGFramework.Core.Tests.Tooling
{
    /// <summary>The usual equipment database, of two slots, checked against a roster wearing three.</summary>
    internal sealed class WhenTheSlotsDifferFromTheRoster
    {
        private EquipmentDatabaseAsset m_Asset;
        private string[]               m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Asset    = EquipmentAuthoring.Usual(null);
            m_Problems = EquipmentExport.Problems(m_Asset, EquipmentAuthoring.Characters(), EquipmentAuthoring.SLOT_COUNT + 1, new EveryKey());
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenTheExportIsRefused()
        {
            Assert.That(m_Problems, Has.Length.EqualTo(1));
        }
    }
}
