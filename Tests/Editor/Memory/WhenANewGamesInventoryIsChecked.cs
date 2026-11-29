using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using UnityEngine;

namespace RPGFramework.Core.Tests.Memory
{
    /// <summary>A map whose inventory of four slots starts a new game with a Potion in the first and a Tent in the second.</summary>
    internal sealed class WhenANewGamesInventoryIsChecked
    {
        private const ulong POTION = 0x1111;
        private const ulong TENT   = 0x2222;

        private VariableMapAsset m_Map;

        [SetUp]
        public void SetUp()
        {
            VariableRecordField[] fields =
            {
                new VariableRecordField(CoreVariables.INVENTORY_ITEM, VariableWidth.ULong, 1, 0),
                new VariableRecordField(CoreVariables.INVENTORY_COUNT, VariableWidth.UShort, 1, 0)
            };

            m_Map = MapAuthoring.Empty();
            m_Map.AllocateRecord(CoreVariables.INVENTORY, MemoryBank.Persistent, fields, 4, string.Empty);

            MapAuthoring.AddElementDefault(m_Map, CoreVariables.INVENTORY, 0, CoreVariables.INVENTORY_ITEM, 0, POTION);
            MapAuthoring.AddElementDefault(m_Map, CoreVariables.INVENTORY, 1, CoreVariables.INVENTORY_ITEM, 0, TENT);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Map);
        }

        [Test]
        public void ThenItemsInSlotsOfTheirOwnAreAccepted()
        {
            string[] problems = Validation.Problems(m_Map);

            Assert.That(problems, Is.Empty);
        }

        [Test]
        public void ThenAnItemInTwoSlotsIsRefused()
        {
            MapAuthoring.AddElementDefault(m_Map, CoreVariables.INVENTORY, 3, CoreVariables.INVENTORY_ITEM, 0, POTION);

            string[] problems = Validation.Problems(m_Map);

            Assert.That(problems, Is.EqualTo(new[] { "'Inventory' starts a new game with one item in slots 0 and 3, where an item has one slot: give it one, with the count of both" }));
        }
    }
}
