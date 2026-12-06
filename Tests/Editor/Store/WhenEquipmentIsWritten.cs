using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>A roster of two records, each a character and three equipment slots; a Rod put in the second's third slot.</summary>
    internal sealed class WhenEquipmentIsWritten
    {
        private const ulong  ROD       = 0x3333;
        private const ushort ROSTER    = 8;
        private const int    RECORD    = 32;
        private const int    EQUIPMENT = 8;
        private const int    SLOTS     = 3;
        private const int    SECOND    = 1;
        private const int    THIRD     = 2;

        private IMemoryService  m_Memory;
        private IEquipmentStore m_Store;

        [SetUp]
        public void SetUp()
        {
            VariableRecordField[] fields =
            {
                new VariableRecordField(CoreVariables.ROSTER_CHARACTER, VariableWidth.ULong, 1, 0),
                new VariableRecordField(CoreVariables.ROSTER_EQUIPMENT, VariableWidth.ULong, SLOTS, 0)
            };

            TestVariableMap map = new TestVariableMap().AddRecord(CoreVariables.ROSTER, MemoryBank.Persistent, ROSTER, 2, fields);

            m_Memory = TestMemory.Make(128);
            m_Store  = new EquipmentStore(m_Memory, map);
            m_Store.SetEquipped(SECOND, THIRD, ROD);
        }

        [Test]
        public void ThenItReadsBack()
        {
            Assert.That(m_Store.GetEquipped(SECOND, THIRD), Is.EqualTo(ROD));
        }

        [Test]
        public void ThenItIsInTheRecordsSlot()
        {
            ushort slot = (ushort)(ROSTER + SECOND * RECORD + EQUIPMENT + THIRD * sizeof(ulong));

            Assert.That(m_Memory.ReadUlong(MemoryBank.Persistent, slot), Is.EqualTo(ROD));
        }

        [Test]
        public void ThenAnotherSlotIsUntouched()
        {
            Assert.That(m_Store.GetEquipped(SECOND, 1), Is.Zero);
        }

        [Test]
        public void ThenTheSlotCountIsTheFields()
        {
            Assert.That(m_Store.SlotCount, Is.EqualTo(SLOTS));
        }
    }
}
