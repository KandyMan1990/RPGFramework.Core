using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>Every slot of the equipment inventory holding a piece, one each, and a Charm added.</summary>
    internal sealed class WhenTheEquipmentInventoryIsFull
    {
        private IEquipmentInventoryStore m_Store;

        [SetUp]
        public void SetUp()
        {
            IMemoryService memory = EquipmentInventories.Memory();

            EquipmentInventories.Put(memory, 0, EquipmentInventories.SWORD, 1);
            EquipmentInventories.Put(memory, 1, EquipmentInventories.MAIL,  1);
            EquipmentInventories.Put(memory, 2, EquipmentInventories.ROD,   1);

            m_Store = EquipmentInventories.Store(memory);
            m_Store.AddItem(EquipmentInventories.CHARM, 1);
        }

        [Test]
        public void ThenANewPieceHasNoRoom()
        {
            Assert.That(m_Store.GetRoom(EquipmentInventories.CHARM), Is.Zero);
        }

        [Test]
        public void ThenItIsNotAdded()
        {
            Assert.That(m_Store.GetItemCount(EquipmentInventories.CHARM), Is.Zero);
        }

        [Test]
        public void ThenAPieceHeldStillHasRoom()
        {
            Assert.That(m_Store.GetRoom(EquipmentInventories.ROD), Is.EqualTo(EquipmentInventories.MAXIMUM - 1));
        }
    }
}
