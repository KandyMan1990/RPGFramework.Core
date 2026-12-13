using System;
using RPGFramework.Core.Editor;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>
    /// Equipment databases written as an author writes them, through the asset's serialized properties. The usual one has
    /// three kinds, Sword with an icon, Rod and Armour without; two slots, Weapon taking swords and rods, never empty, with
    /// its own sound, and Body taking armour, which may be empty; and three pieces: an IronSword the Hero wears, priced, an
    /// OakRod the Mage wears, keyed in a sheet of its own with no description and no price, and ChainMail anyone wears,
    /// priced.
    /// </summary>
    internal static class EquipmentAuthoring
    {
        internal const string SWORD  = "Sword";
        internal const string ROD    = "Rod";
        internal const string ARMOUR = "Armour";

        internal const string WEAPON = "Weapon";
        internal const string BODY   = "Body";

        internal const string WEAPON_NAME = "Equipment/Weapon";
        internal const string BODY_NAME   = "Equipment/Body";

        internal const ulong WEAPON_SOUND = 0x5A0D;

        internal const string IRON_SWORD = "IronSword";
        internal const string OAK_ROD    = "OakRod";
        internal const string CHAIN_MAIL = "ChainMail";

        internal const string IRON_SWORD_NAME        = "Equipment/IronSword";
        internal const string IRON_SWORD_DESCRIPTION = "Equipment/IronSwordHelp";
        internal const string OAK_ROD_NAME           = "Gear/OakRod";
        internal const string CHAIN_MAIL_NAME        = "Equipment/ChainMail";
        internal const string CHAIN_MAIL_DESCRIPTION = "Equipment/ChainMailHelp";

        internal const uint IRON_SWORD_PRICE      = 300;
        internal const uint IRON_SWORD_SELL_PRICE = 75;
        internal const uint CHAIN_MAIL_PRICE      = 500;
        internal const uint CHAIN_MAIL_SELL_PRICE = 250;

        internal const string HERO = "Hero";
        internal const string MAGE = "Mage";

        internal const int WEAPON_SLOT = 0;
        internal const int BODY_SLOT   = 1;
        internal const int SLOT_COUNT  = 2;

        internal const int IRON_SWORD_PIECE = 0;
        internal const int OAK_ROD_PIECE    = 1;
        internal const int CHAIN_MAIL_PIECE = 2;

        internal static EquipmentDatabaseAsset Usual(Sprite icon)
        {
            EquipmentDatabaseAsset database = ScriptableObject.CreateInstance<EquipmentDatabaseAsset>();

            AddKind(database, SWORD, icon);
            AddKind(database, ROD, null);
            AddKind(database, ARMOUR, null);

            AddSlot(database, WEAPON, WEAPON_NAME, new[] { SWORD, ROD }, false, WEAPON_SOUND);
            AddSlot(database, BODY, BODY_NAME, new[] { ARMOUR }, true, 0);

            AddPiece(database, IRON_SWORD, IRON_SWORD_NAME, IRON_SWORD_DESCRIPTION, SWORD, new[] { HERO });
            AddPiece(database, OAK_ROD, OAK_ROD_NAME, string.Empty, ROD, new[] { MAGE });
            AddPiece(database, CHAIN_MAIL, CHAIN_MAIL_NAME, CHAIN_MAIL_DESCRIPTION, ARMOUR, Array.Empty<string>());

            SetPrices(database, IRON_SWORD_PIECE, IRON_SWORD_PRICE, IRON_SWORD_SELL_PRICE);
            SetPrices(database, CHAIN_MAIL_PIECE, CHAIN_MAIL_PRICE, CHAIN_MAIL_SELL_PRICE);

            return database;
        }

        /// <summary>The characters the usual database names, as the project's character databases would hold them.</summary>
        internal static ICharacterNames Characters()
        {
            return new FakeCharacterNames(new[] { HERO, MAGE });
        }

        internal static void AddKind(EquipmentDatabaseAsset database, string name, Sprite icon)
        {
            SerializedObject   asset = new SerializedObject(database);
            SerializedProperty kinds = asset.FindProperty(EquipmentDatabaseAsset.KINDS);

            kinds.InsertArrayElementAtIndex(kinds.arraySize);

            SerializedProperty kind = kinds.GetArrayElementAtIndex(kinds.arraySize - 1);

            kind.FindPropertyRelative(KindEntry.NAME).stringValue          = name;
            kind.FindPropertyRelative(KindEntry.ICON).objectReferenceValue = icon;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static void AddSlot(EquipmentDatabaseAsset database, string name, string nameKey, string[] kinds, bool canBeEmpty, ulong sound)
        {
            SerializedObject   asset = new SerializedObject(database);
            SerializedProperty slots = asset.FindProperty(EquipmentDatabaseAsset.SLOTS);

            slots.InsertArrayElementAtIndex(slots.arraySize);

            SerializedProperty slot = slots.GetArrayElementAtIndex(slots.arraySize - 1);

            slot.FindPropertyRelative(EquipSlotEntry.NAME).stringValue       = name;
            slot.FindPropertyRelative(EquipSlotEntry.NAME_KEY).stringValue   = nameKey;
            slot.FindPropertyRelative(EquipSlotEntry.CAN_BE_EMPTY).boolValue = canBeEmpty;
            slot.FindPropertyRelative(EquipSlotEntry.SOUND).ulongValue       = sound;
            WriteNames(slot.FindPropertyRelative(EquipSlotEntry.KINDS), kinds);

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static void AddPiece(EquipmentDatabaseAsset database, string name, string nameKey, string descriptionKey, string kind, string[] wornBy)
        {
            SerializedObject   asset  = new SerializedObject(database);
            SerializedProperty pieces = asset.FindProperty(EquipmentDatabaseAsset.PIECES);

            pieces.InsertArrayElementAtIndex(pieces.arraySize);

            SerializedProperty piece = pieces.GetArrayElementAtIndex(pieces.arraySize - 1);

            piece.FindPropertyRelative(EquipmentEntry.NAME).stringValue            = name;
            piece.FindPropertyRelative(EquipmentEntry.NAME_KEY).stringValue        = nameKey;
            piece.FindPropertyRelative(EquipmentEntry.DESCRIPTION_KEY).stringValue = descriptionKey;
            piece.FindPropertyRelative(EquipmentEntry.KIND).stringValue            = kind;
            WriteNames(piece.FindPropertyRelative(EquipmentEntry.WORN_BY), wornBy);

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Sets one of a slot's text fields, by the field's serialized name.</summary>
        internal static void SetSlotText(EquipmentDatabaseAsset database, int index, string field, string value)
        {
            SerializedObject asset = new SerializedObject(database);

            Slot(asset, index).FindPropertyRelative(field).stringValue = value;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Sets the kinds a slot takes.</summary>
        internal static void SetSlotKinds(EquipmentDatabaseAsset database, int index, string[] kinds)
        {
            SerializedObject asset = new SerializedObject(database);

            WriteNames(Slot(asset, index).FindPropertyRelative(EquipSlotEntry.KINDS), kinds);

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Sets one of a piece's text fields, by the field's serialized name.</summary>
        internal static void SetPieceText(EquipmentDatabaseAsset database, int index, string field, string value)
        {
            SerializedObject asset = new SerializedObject(database);

            Piece(asset, index).FindPropertyRelative(field).stringValue = value;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Sets what a shop asks for one of a piece, and what it gives for one.</summary>
        internal static void SetPrices(EquipmentDatabaseAsset database, int index, uint price, uint sellPrice)
        {
            SerializedObject asset = new SerializedObject(database);

            Piece(asset, index).FindPropertyRelative(EquipmentEntry.PRICE).uintValue      = price;
            Piece(asset, index).FindPropertyRelative(EquipmentEntry.SELL_PRICE).uintValue = sellPrice;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Sets the characters who may wear a piece.</summary>
        internal static void SetWornBy(EquipmentDatabaseAsset database, int index, string[] wornBy)
        {
            SerializedObject asset = new SerializedObject(database);

            WriteNames(Piece(asset, index).FindPropertyRelative(EquipmentEntry.WORN_BY), wornBy);

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void WriteNames(SerializedProperty list, string[] names)
        {
            list.arraySize = names.Length;

            for (int i = 0; i < names.Length; i++)
            {
                list.GetArrayElementAtIndex(i).stringValue = names[i];
            }
        }

        private static SerializedProperty Slot(SerializedObject asset, int index)
        {
            return asset.FindProperty(EquipmentDatabaseAsset.SLOTS).GetArrayElementAtIndex(index);
        }

        private static SerializedProperty Piece(SerializedObject asset, int index)
        {
            return asset.FindProperty(EquipmentDatabaseAsset.PIECES).GetArrayElementAtIndex(index);
        }
    }
}
