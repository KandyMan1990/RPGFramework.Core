using System;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>
    /// Shop databases written as an author writes them, through the asset's serialized properties. The usual one has a
    /// trade sound and two shops over the usual items and equipment: a GeneralStore selling a Potion, and a Tent while
    /// RareWares and ChapterTwo hold; and an Armoury, its name in a sheet of its own, selling ChainMail, a Potion and an
    /// IronSword.
    /// </summary>
    internal static class ShopAuthoring
    {
        internal const string GENERAL_STORE = "GeneralStore";
        internal const string ARMOURY       = "Armoury";

        internal const string GENERAL_STORE_NAME = "Shops/GeneralStore";
        internal const string ARMOURY_NAME       = "Town/Armoury";

        internal const string RARE_WARES  = "RareWares";
        internal const string CHAPTER_TWO = "ChapterTwo";

        internal const ulong TRADE_SOUND = 0x7ADE;

        internal const int GENERAL_STORE_SHOP = 0;
        internal const int ARMOURY_SHOP       = 1;

        internal const int POTION_WARE = 0;
        internal const int TENT_WARE   = 1;

        internal static ShopDatabaseAsset Usual()
        {
            ShopDatabaseAsset database = ScriptableObject.CreateInstance<ShopDatabaseAsset>();

            SetTradeSound(database, TRADE_SOUND);

            AddShop(database, GENERAL_STORE, GENERAL_STORE_NAME);
            AddWare(database, GENERAL_STORE_SHOP, GoodsSources.ITEMS, ItemAuthoring.POTION, Array.Empty<string>());
            AddWare(database, GENERAL_STORE_SHOP, GoodsSources.ITEMS, ItemAuthoring.TENT, new[] { RARE_WARES, CHAPTER_TWO });

            AddShop(database, ARMOURY, ARMOURY_NAME);
            AddWare(database, ARMOURY_SHOP, GoodsSources.EQUIPMENT, EquipmentAuthoring.CHAIN_MAIL, Array.Empty<string>());
            AddWare(database, ARMOURY_SHOP, GoodsSources.ITEMS, ItemAuthoring.POTION, Array.Empty<string>());
            AddWare(database, ARMOURY_SHOP, GoodsSources.EQUIPMENT, EquipmentAuthoring.IRON_SWORD, Array.Empty<string>());

            return database;
        }

        /// <summary>The single Bools the usual database names, as the project's variable map would hold them.</summary>
        internal static string[] Bools() => new[] { CHAPTER_TWO, RARE_WARES };

        /// <summary>The goods these databases hold, as the project's would be found.</summary>
        internal static IGoodsNames[] Goods(ItemDatabaseAsset items, EquipmentDatabaseAsset equipment)
        {
            return new IGoodsNames[] { new ItemGoodsNames(items.Items), new EquipmentGoodsNames(equipment.Pieces) };
        }

        internal static void SetTradeSound(ShopDatabaseAsset database, ulong sound)
        {
            SerializedObject asset = new SerializedObject(database);

            asset.FindProperty(ShopDatabaseAsset.TRADE_SOUND).ulongValue = sound;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static void AddShop(ShopDatabaseAsset database, string name, string nameKey)
        {
            SerializedObject   asset = new SerializedObject(database);
            SerializedProperty shops = asset.FindProperty(ShopDatabaseAsset.SHOPS);

            shops.InsertArrayElementAtIndex(shops.arraySize);

            SerializedProperty shop = shops.GetArrayElementAtIndex(shops.arraySize - 1);

            shop.FindPropertyRelative(ShopEntry.NAME).stringValue     = name;
            shop.FindPropertyRelative(ShopEntry.NAME_KEY).stringValue = nameKey;
            shop.FindPropertyRelative(ShopEntry.WARES).ClearArray();

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static void AddWare(ShopDatabaseAsset database, int shop, string source, string name, string[] shownWhen)
        {
            SerializedObject   asset = new SerializedObject(database);
            SerializedProperty wares = Shop(asset, shop).FindPropertyRelative(ShopEntry.WARES);

            wares.InsertArrayElementAtIndex(wares.arraySize);

            WriteWare(wares.GetArrayElementAtIndex(wares.arraySize - 1), source, name, shownWhen);

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Makes one of a shop's wares another.</summary>
        internal static void SetWare(ShopDatabaseAsset database, int shop, int ware, string source, string name, string[] shownWhen)
        {
            SerializedObject asset = new SerializedObject(database);

            WriteWare(Shop(asset, shop).FindPropertyRelative(ShopEntry.WARES).GetArrayElementAtIndex(ware), source, name, shownWhen);

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Sets one of a shop's text fields, by the field's serialized name.</summary>
        internal static void SetShopText(ShopDatabaseAsset database, int shop, string field, string value)
        {
            SerializedObject asset = new SerializedObject(database);

            Shop(asset, shop).FindPropertyRelative(field).stringValue = value;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void WriteWare(SerializedProperty ware, string source, string name, string[] shownWhen)
        {
            SerializedProperty when = ware.FindPropertyRelative(ShopWareEntry.SHOWN_WHEN);

            ware.FindPropertyRelative(ShopWareEntry.SOURCE).stringValue = source;
            ware.FindPropertyRelative(ShopWareEntry.NAME).stringValue   = name;
            when.arraySize = shownWhen.Length;

            for (int i = 0; i < shownWhen.Length; i++)
            {
                when.GetArrayElementAtIndex(i).stringValue = shownWhen[i];
            }
        }

        private static SerializedProperty Shop(SerializedObject asset, int index)
        {
            return asset.FindProperty(ShopDatabaseAsset.SHOPS).GetArrayElementAtIndex(index);
        }
    }
}
