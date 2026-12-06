using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>The equipment inventory holding 40 Swords, then 99 Mail, the most a slot holds, then an empty slot.</summary>
    internal sealed class WhenTheEquipmentInventoryIsAskedForRoom
    {
        private const ushort SWORDS = 40;

        private IEquipmentInventoryStore m_Store;

        [SetUp]
        public void SetUp()
        {
            IMemoryService memory = EquipmentInventories.Memory();

            EquipmentInventories.Put(memory, 0, EquipmentInventories.SWORD, SWORDS);
            EquipmentInventories.Put(memory, 1, EquipmentInventories.MAIL,  EquipmentInventories.MAXIMUM);

            m_Store = EquipmentInventories.Store(memory);
        }

        [Test]
        public void ThenThePiecesOwnSlotCounts()
        {
            Assert.That(m_Store.GetRoom(EquipmentInventories.SWORD), Is.EqualTo(EquipmentInventories.MAXIMUM - SWORDS));
        }

        [Test]
        public void ThenAnEmptySlotCounts()
        {
            Assert.That(m_Store.GetRoom(EquipmentInventories.ROD), Is.EqualTo(EquipmentInventories.MAXIMUM));
        }

        [Test]
        public void ThenAFullOneHasNone()
        {
            Assert.That(m_Store.GetRoom(EquipmentInventories.MAIL), Is.Zero);
        }
    }
}
