using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Tooling;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>The usual equipment database exported and read back as a player reads it.</summary>
    internal sealed class WhenAnEquipmentDatabaseIsExported
    {
        private Sprite                 m_Icon;
        private EquipmentDatabaseAsset m_Asset;
        private IEquipmentDatabase     m_Database;
        private ulong                  m_IronSword;
        private ulong                  m_OakRod;
        private ulong                  m_ChainMail;

        [SetUp]
        public void SetUp()
        {
            m_Icon  = ItemAuthoring.Icon();
            m_Asset = EquipmentAuthoring.Usual(m_Icon);

            byte[] file = EquipmentExport.Write(m_Asset, new FakeIconEncoder(1), new EveryKey());

            m_Database  = EquipmentFile.Read(file);
            m_IronSword = Fnv1a64.Hash(EquipmentAuthoring.IRON_SWORD);
            m_OakRod    = Fnv1a64.Hash(EquipmentAuthoring.OAK_ROD);
            m_ChainMail = Fnv1a64.Hash(EquipmentAuthoring.CHAIN_MAIL);
        }

        [TearDown]
        public void TearDown()
        {
            m_Database.Dispose();
            Object.DestroyImmediate(m_Asset);
            ItemAuthoring.Destroy(m_Icon);
        }

        [Test]
        public void ThenEachPieceComesBack()
        {
            bool ironSword = m_Database.TryGetDefinition(m_IronSword, out EquipmentDefinition sword);
            bool oakRod    = m_Database.TryGetDefinition(m_OakRod, out _);
            bool chainMail = m_Database.TryGetDefinition(m_ChainMail, out _);

            Assert.That(ironSword && oakRod && chainMail, Is.True);
            Assert.That(sword.Piece, Is.EqualTo(m_IronSword));
        }

        [Test]
        public void ThenAPieceHoldsItsKeysAndKind()
        {
            ulong name        = Fnv1a64.Hash(EquipmentAuthoring.IRON_SWORD_NAME);
            ulong description = Fnv1a64.Hash(EquipmentAuthoring.IRON_SWORD_DESCRIPTION);
            ulong sword       = Fnv1a64.Hash(EquipmentAuthoring.SWORD);

            m_Database.TryGetDefinition(m_IronSword, out EquipmentDefinition ironSword);

            Assert.That(ironSword.NameKey, Is.EqualTo(name));
            Assert.That(ironSword.DescriptionKey, Is.EqualTo(description));
            Assert.That(ironSword.Kind, Is.EqualTo(sword));
        }

        [Test]
        public void ThenAPieceWithNoDescriptionHoldsZero()
        {
            m_Database.TryGetDefinition(m_OakRod, out EquipmentDefinition oakRod);

            Assert.That(oakRod.DescriptionKey, Is.Zero);
        }

        [Test]
        public void ThenEachSlotComesBack()
        {
            ulong weapon = Fnv1a64.Hash(EquipmentAuthoring.WEAPON);
            ulong body   = Fnv1a64.Hash(EquipmentAuthoring.BODY);

            Assert.That(m_Database.Slots.Count, Is.EqualTo(2));
            Assert.That(new[] { m_Database.Slots[0].Slot, m_Database.Slots[1].Slot }, Is.EqualTo(new[] { weapon, body }));
        }

        [Test]
        public void ThenASlotHoldsItsKeyAndSound()
        {
            ulong               name   = Fnv1a64.Hash(EquipmentAuthoring.WEAPON_NAME);
            EquipSlotDefinition weapon = m_Database.Slots[EquipmentAuthoring.WEAPON_SLOT];

            Assert.That(weapon.NameKey, Is.EqualTo(name));
            Assert.That(weapon.Sound, Is.EqualTo(EquipmentAuthoring.WEAPON_SOUND));
        }

        [Test]
        public void ThenASlotTakesItsKindsAlone()
        {
            EquipSlotDefinition weapon = m_Database.Slots[EquipmentAuthoring.WEAPON_SLOT];

            bool sword  = weapon.Takes(Fnv1a64.Hash(EquipmentAuthoring.SWORD));
            bool rod    = weapon.Takes(Fnv1a64.Hash(EquipmentAuthoring.ROD));
            bool armour = weapon.Takes(Fnv1a64.Hash(EquipmentAuthoring.ARMOUR));

            Assert.That(new[] { sword, rod, armour }, Is.EqualTo(new[] { true, true, false }));
        }

        [Test]
        public void ThenWhetherASlotMayBeEmptyComesBack()
        {
            bool weapon = m_Database.Slots[EquipmentAuthoring.WEAPON_SLOT].CanBeEmpty;
            bool body   = m_Database.Slots[EquipmentAuthoring.BODY_SLOT].CanBeEmpty;

            Assert.That(new[] { weapon, body }, Is.EqualTo(new[] { false, true }));
        }

        [Test]
        public void ThenWhoMayWearItComesBack()
        {
            ulong hero = Fnv1a64.Hash(EquipmentAuthoring.HERO);
            ulong mage = Fnv1a64.Hash(EquipmentAuthoring.MAGE);

            m_Database.TryGetDefinition(m_IronSword, out EquipmentDefinition ironSword);

            Assert.That(ironSword.CanBeWornBy(hero), Is.True);
            Assert.That(ironSword.CanBeWornBy(mage), Is.False);
        }

        [Test]
        public void ThenEverySheetTheKeysAreInIsNamedOnceInOrder()
        {
            Assert.That(m_Database.Sheets, Is.EqualTo(new[] { Fnv1a64.Hash("Equipment"), Fnv1a64.Hash("Gear") }));
        }

        [Test]
        public void ThenAKindsIconIsMadeFromTheFilesEnd()
        {
            Sprite  icon = m_Database.GetKindIcon(Fnv1a64.Hash(EquipmentAuthoring.SWORD));
            Vector2 size = new Vector2(4f, 2f);

            Assert.That(icon.rect.size, Is.EqualTo(size));
        }

        [Test]
        public void ThenAKindWithNoIconHasNone()
        {
            Sprite icon = m_Database.GetKindIcon(Fnv1a64.Hash(EquipmentAuthoring.ROD));

            Assert.That(icon, Is.Null);
        }
    }
}
