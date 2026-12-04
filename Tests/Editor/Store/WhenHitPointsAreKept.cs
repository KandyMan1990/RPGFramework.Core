using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>
    /// A roster of three records, each a character, whether they joined, their HP and their maximum, the second's
    /// maximum 250; the second's HP set to 120 through the store.
    /// </summary>
    internal sealed class WhenHitPointsAreKept
    {
        private const ushort ROSTER     = 8;
        private const int    RECORD     = 17;
        private const int    HP         = 9;
        private const int    MAX_HP     = 13;
        private const int    SECOND     = 1;
        private const uint   MAXIMUM    = 250;
        private const int    HIT_POINTS = 120;

        private IMemoryService m_Memory;
        private IHitPointStore m_Store;

        [SetUp]
        public void SetUp()
        {
            VariableRecordField[] fields =
            {
                new VariableRecordField(CoreVariables.ROSTER_CHARACTER, VariableWidth.ULong, 1, 0),
                new VariableRecordField(CoreVariables.ROSTER_JOINED, VariableWidth.Bool, 1, 0),
                new VariableRecordField(CoreVariables.ROSTER_HP, VariableWidth.UInt, 1, 0),
                new VariableRecordField(CoreVariables.ROSTER_MAX_HP, VariableWidth.UInt, 1, 0)
            };

            TestVariableMap map = new TestVariableMap().AddRecord(CoreVariables.ROSTER, MemoryBank.Persistent, ROSTER, 3, fields);

            m_Memory = TestMemory.Make(64);
            m_Memory.WriteUint(MemoryBank.Persistent, Field(SECOND, MAX_HP), MAXIMUM);

            m_Store = new HitPointStore(m_Memory, map);
            m_Store.SetHitPoints(SECOND, HIT_POINTS);
        }

        [Test]
        public void ThenTheyComeBack()
        {
            Assert.That(m_Store.GetHitPoints(SECOND), Is.EqualTo(HIT_POINTS));
        }

        [Test]
        public void ThenTheyAreInTheRecordsHpField()
        {
            Assert.That(m_Memory.ReadUint(MemoryBank.Persistent, Field(SECOND, HP)), Is.EqualTo(HIT_POINTS));
        }

        [Test]
        public void ThenTheMaximumIsReadFromItsField()
        {
            Assert.That(m_Store.GetMaxHitPoints(SECOND), Is.EqualTo(MAXIMUM));
        }

        [Test]
        public void ThenAnotherRecordIsUntouched()
        {
            Assert.That(m_Store.GetHitPoints(0), Is.Zero);
        }

        private static ushort Field(int record, int field) => (ushort)(ROSTER + record * RECORD + field);
    }
}
