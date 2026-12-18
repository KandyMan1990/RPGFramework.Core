using NUnit.Framework;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Databases;
using UnityEngine;

namespace RPGFramework.Core.Tests.Tooling
{
    /// <summary>
    /// The usual equipment database, which can be exported, its wearers checked against the Hero and the Mage, each test
    /// giving it one flaw that stops the export.
    /// </summary>
    internal sealed class WhenAnEquipmentDatabaseIsChecked
    {
        private EquipmentDatabaseAsset m_Asset;
        private ICharacterNames        m_Characters;

        [SetUp]
        public void SetUp()
        {
            m_Asset      = EquipmentAuthoring.Usual(null);
            m_Characters = EquipmentAuthoring.Characters();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenTheUsualDatabaseHasNoProblems()
        {
            string[] problems = EquipmentExport.Problems(m_Asset, m_Characters, EquipmentAuthoring.SLOT_COUNT, new EveryKey());

            Assert.That(problems, Is.Empty);
        }

        [Test]
        public void ThenASlotTakingNoKindIsAProblem()
        {
            EquipmentAuthoring.SetSlotKinds(m_Asset, EquipmentAuthoring.BODY_SLOT, System.Array.Empty<string>());

            string[] problems = EquipmentExport.Problems(m_Asset, m_Characters, EquipmentAuthoring.SLOT_COUNT, new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Body takes no kind" }));
        }

        [Test]
        public void ThenAnUndeclaredKindIsAProblem()
        {
            EquipmentAuthoring.SetSlotKinds(m_Asset, EquipmentAuthoring.WEAPON_SLOT, new[] { EquipmentAuthoring.SWORD, "Axe" });

            string[] problems = EquipmentExport.Problems(m_Asset, m_Characters, EquipmentAuthoring.SLOT_COUNT, new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Weapon takes 'Axe', which the database does not declare" }));
        }

        [Test]
        public void ThenAPieceOfAnUndeclaredKindIsAProblem()
        {
            EquipmentAuthoring.SetPieceText(m_Asset, EquipmentAuthoring.IRON_SWORD_PIECE, EquipmentEntry.KIND, "Axe");

            string[] problems = EquipmentExport.Problems(m_Asset, m_Characters, EquipmentAuthoring.SLOT_COUNT, new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "IronSword is of kind 'Axe', which the database does not declare" }));
        }

        [Test]
        public void ThenASharedNameIsAProblem()
        {
            EquipmentAuthoring.SetPieceText(m_Asset, EquipmentAuthoring.CHAIN_MAIL_PIECE, EquipmentEntry.NAME, EquipmentAuthoring.IRON_SWORD);

            string[] problems = EquipmentExport.Problems(m_Asset, m_Characters, EquipmentAuthoring.SLOT_COUNT, new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Pieces 0 and 2 are both named IronSword" }));
        }

        [Test]
        public void ThenTwoSlotsOfOneNameAreAProblem()
        {
            EquipmentAuthoring.SetSlotText(m_Asset, EquipmentAuthoring.BODY_SLOT, EquipSlotEntry.NAME, EquipmentAuthoring.WEAPON);

            string[] problems = EquipmentExport.Problems(m_Asset, m_Characters, EquipmentAuthoring.SLOT_COUNT, new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Slots 0 and 1 are both named Weapon" }));
        }

        [Test]
        public void ThenAnUnknownCharacterIsAProblem()
        {
            EquipmentAuthoring.SetWornBy(m_Asset, EquipmentAuthoring.OAK_ROD_PIECE, new[] { "Stranger" });

            string[] problems = EquipmentExport.Problems(m_Asset, m_Characters, EquipmentAuthoring.SLOT_COUNT, new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "OakRod is worn by 'Stranger', whom no character database holds" }));
        }

        [Test]
        public void ThenAWearerLeftEmptyIsAProblem()
        {
            EquipmentAuthoring.SetWornBy(m_Asset, EquipmentAuthoring.OAK_ROD_PIECE, new[] { EquipmentAuthoring.MAGE, string.Empty });

            string[] problems = EquipmentExport.Problems(m_Asset, m_Characters, EquipmentAuthoring.SLOT_COUNT, new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "OakRod's wearer 1 names no one" }));
        }

        [Test]
        public void ThenASlotsKeyNotWrittenSheetSlashKeyIsAProblem()
        {
            EquipmentAuthoring.SetSlotText(m_Asset, EquipmentAuthoring.WEAPON_SLOT, EquipSlotEntry.NAME_KEY, "Weapon");

            string[] problems = EquipmentExport.Problems(m_Asset, m_Characters, EquipmentAuthoring.SLOT_COUNT, new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Weapon's name key 'Weapon' is not written Sheet/Key" }));
        }
    }
}
