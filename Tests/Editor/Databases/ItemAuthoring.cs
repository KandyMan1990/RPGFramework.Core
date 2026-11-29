using RPGFramework.Core.Editor;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>
    /// Item databases written as an author writes them, through the asset's serialized properties. The usual one has two
    /// kinds, Recovery with an icon and Key without, and three items: a Potion and a Tent of Recovery, their names in two
    /// sheets, and a Key with no description.
    /// </summary>
    internal static class ItemAuthoring
    {
        internal const string RECOVERY = "Recovery";
        internal const string KEY_KIND = "Key";

        internal const string POTION = "Potion";
        internal const string TENT   = "Tent";
        internal const string KEY    = "Key";

        internal const string POTION_NAME        = "Items/Potion";
        internal const string POTION_DESCRIPTION = "Items/PotionHelp";
        internal const string TENT_NAME          = "Camp/Tent";
        internal const string TENT_DESCRIPTION   = "Camp/TentHelp";
        internal const string KEY_NAME           = "Items/Key";

        internal static ItemDatabaseAsset Usual(Sprite icon)
        {
            ItemDatabaseAsset database = ScriptableObject.CreateInstance<ItemDatabaseAsset>();

            AddKind(database, RECOVERY, icon);
            AddKind(database, KEY_KIND, null);

            AddItem(database, POTION, POTION_NAME, POTION_DESCRIPTION, RECOVERY, true, true);
            AddItem(database, TENT, TENT_NAME, TENT_DESCRIPTION, RECOVERY, true, false);
            AddItem(database, KEY, KEY_NAME, string.Empty, KEY_KIND, false, false);

            return database;
        }

        internal static void AddKind(ItemDatabaseAsset database, string name, Sprite icon)
        {
            SerializedObject   asset = new SerializedObject(database);
            SerializedProperty kinds = asset.FindProperty(ItemDatabaseAsset.KINDS);

            kinds.InsertArrayElementAtIndex(kinds.arraySize);

            SerializedProperty kind = kinds.GetArrayElementAtIndex(kinds.arraySize - 1);

            kind.FindPropertyRelative(ItemKindEntry.NAME).stringValue          = name;
            kind.FindPropertyRelative(ItemKindEntry.ICON).objectReferenceValue = icon;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static void AddItem(ItemDatabaseAsset database, string name, string nameKey, string descriptionKey, string kind, bool usableInMenu, bool usableInBattle)
        {
            SerializedObject   asset = new SerializedObject(database);
            SerializedProperty items = asset.FindProperty(ItemDatabaseAsset.ITEMS);

            items.InsertArrayElementAtIndex(items.arraySize);

            SerializedProperty item = items.GetArrayElementAtIndex(items.arraySize - 1);

            item.FindPropertyRelative(ItemEntry.NAME).stringValue            = name;
            item.FindPropertyRelative(ItemEntry.NAME_KEY).stringValue        = nameKey;
            item.FindPropertyRelative(ItemEntry.DESCRIPTION_KEY).stringValue = descriptionKey;
            item.FindPropertyRelative(ItemEntry.KIND).stringValue            = kind;
            item.FindPropertyRelative(ItemEntry.USABLE_IN_MENU).boolValue    = usableInMenu;
            item.FindPropertyRelative(ItemEntry.USABLE_IN_BATTLE).boolValue  = usableInBattle;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Sets one of an item's text fields, by the field's serialized name.</summary>
        internal static void SetItemText(ItemDatabaseAsset database, int index, string field, string value)
        {
            SerializedObject   asset = new SerializedObject(database);
            SerializedProperty item  = asset.FindProperty(ItemDatabaseAsset.ITEMS).GetArrayElementAtIndex(index);

            item.FindPropertyRelative(field).stringValue = value;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>A 4 × 2 icon, point filtered, 16 pixels to the unit, and its texture readable for its PNG.</summary>
        internal static Sprite Icon()
        {
            Texture2D texture = new Texture2D(4, 2, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            Rect      whole   = new Rect(0f, 0f, 4f, 2f);
            Vector2   centre  = new Vector2(0.5f, 0.5f);

            texture.Apply();

            return Sprite.Create(texture, whole, centre, 16f);
        }

        internal static void Destroy(Sprite icon)
        {
            Texture2D texture = icon.texture;

            Object.DestroyImmediate(icon);
            Object.DestroyImmediate(texture);
        }
    }
}
