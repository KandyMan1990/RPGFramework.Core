using System;
using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;

namespace RPGFramework.Core.Tests.Memory
{
    /// <summary>Core's own declaration of the roster checked against a roster whose equipment and statuses are the game's to size.</summary>
    internal sealed class WhenAMapsEquipmentIsValidated
    {
        // Not Core's own count, which is the game's to change too.
        private const int STATUS_SLOTS = 4;

        private RequiredVariable[] m_Required;

        [SetUp]
        public void SetUp()
        {
            m_Required = new[] { CoresRoster() };
        }

        [Test]
        public void ThenAnyCountIsAccepted()
        {
            TestVariableMap map = Map(VariableWidth.ULong, 5, 1);

            Assert.IsEmpty(Problems(map));
        }

        [Test]
        public void ThenAnotherWidthIsRefused()
        {
            TestVariableMap map = Map(VariableWidth.UInt, 3, 1);

            Assert.AreEqual(1, Problems(map).Length);
        }

        [Test]
        public void ThenAnotherFieldsCountIsStillHeld()
        {
            TestVariableMap map = Map(VariableWidth.ULong, 3, 2);

            Assert.AreEqual(1, Problems(map).Length);
        }

        private static RequiredVariable CoresRoster()
        {
            IRequiredVariables declared = new CoreVariables();

            for (int i = 0; i < declared.Variables.Count; i++)
            {
                if (declared.Variables[i].Name == CoreVariables.ROSTER)
                {
                    return declared.Variables[i];
                }
            }

            throw new InvalidOperationException("Core declares no roster");
        }

        private static TestVariableMap Map(VariableWidth equipmentWidth, int equipmentCount, int maxHpCount)
        {
            VariableRecordField[] fields =
            {
                new VariableRecordField(CoreVariables.ROSTER_CHARACTER, VariableWidth.ULong, 1, 0),
                new VariableRecordField(CoreVariables.ROSTER_JOINED, VariableWidth.Bool, 1, 0),
                new VariableRecordField(CoreVariables.ROSTER_LOCKED, VariableWidth.Bool, 1, 0),
                new VariableRecordField(CoreVariables.ROSTER_HP, VariableWidth.UInt, 1, 0),
                new VariableRecordField(CoreVariables.ROSTER_MAX_HP, VariableWidth.UInt, maxHpCount, 0),
                new VariableRecordField(CoreVariables.ROSTER_EQUIPMENT, equipmentWidth, equipmentCount, 0),
                new VariableRecordField(CoreVariables.ROSTER_STATUSES, VariableWidth.ULong, STATUS_SLOTS, 0),
                new VariableRecordField(CoreVariables.ROSTER_EXPERIENCE, VariableWidth.UInt, 1, 0),
                new VariableRecordField(CoreVariables.ROSTER_LEVEL, VariableWidth.UShort, 1, 1)
            };

            return new TestVariableMap().AddRecord(CoreVariables.ROSTER, MemoryBank.Persistent, 0, 8, fields);
        }

        private string[] Problems(IVariableMap map)
        {
            return VariableMapValidation.Validate(map.Variables, map.LastVariableId, m_Required, Array.Empty<IStartModule>());
        }
    }
}
