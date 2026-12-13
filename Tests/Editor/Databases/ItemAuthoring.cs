using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Items;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>
    /// Item databases written as an author writes them, through the asset's serialized properties. The usual one has two
    /// kinds, Recovery with an icon and Key without; Core's Heal, with its sound, an Amount and a Percent, and Core's
    /// Camp, with no sound and Anywhere; and three items: a Potion that heals one member 50 and a Tent that camps all of
    /// them, both Recovery, priced, their names in two sheets, and a Key with no description, no effect and no price.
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

        internal const string HEAL     = CoreItemEffects.HEAL;
        internal const string CAMP     = CoreItemEffects.CAMP;
        internal const string AMOUNT   = CoreEffectDeclarations.AMOUNT;
        internal const string PERCENT  = CoreEffectDeclarations.PERCENT;
        internal const string ANYWHERE = CoreEffectDeclarations.ANYWHERE;

        internal const ulong HEAL_SOUND  = 0x5EA1;
        internal const long  HEAL_AMOUNT = 50;

        internal const uint POTION_PRICE      = 100;
        internal const uint POTION_SELL_PRICE = 40;
        internal const uint TENT_PRICE        = 800;
        internal const uint TENT_SELL_PRICE   = 200;

        internal static ItemDatabaseAsset Usual(Sprite icon)
        {
            ItemDatabaseAsset database = ScriptableObject.CreateInstance<ItemDatabaseAsset>();

            AddKind(database, RECOVERY, icon);
            AddKind(database, KEY_KIND, null);

            AddEffect(database, HEAL, HEAL_SOUND, AMOUNT, EffectArgumentKind.Number, PERCENT, EffectArgumentKind.Number);
            AddEffect(database, CAMP, 0, ANYWHERE, EffectArgumentKind.Toggle, string.Empty, EffectArgumentKind.None);

            AddItem(database, POTION, POTION_NAME, POTION_DESCRIPTION, RECOVERY, true, true);
            AddItem(database, TENT, TENT_NAME, TENT_DESCRIPTION, RECOVERY, true, false);
            AddItem(database, KEY, KEY_NAME, string.Empty, KEY_KIND, false, false);

            SetItemEffect(database, 0, HEAL, ItemTarget.One, false);
            SetItemNumber(database, 0, ItemEntry.FIRST_ARGUMENT, HEAL_AMOUNT);
            SetItemEffect(database, 1, CAMP, ItemTarget.All, false);

            SetItemPrices(database, 0, POTION_PRICE, POTION_SELL_PRICE);
            SetItemPrices(database, 1, TENT_PRICE, TENT_SELL_PRICE);

            return database;
        }

        internal static void AddEffect(ItemDatabaseAsset database, string name, ulong sound, string firstLabel, EffectArgumentKind first, string secondLabel, EffectArgumentKind second)
        {
            EffectAuthoring.AddEffect(database, ItemDatabaseAsset.EFFECTS, name, sound, firstLabel, first, secondLabel, second);
        }

        /// <summary>Sets an item's effect, whom it is used on, and whether choosing whom finds a member it would change.</summary>
        internal static void SetItemEffect(ItemDatabaseAsset database, int index, string effect, ItemTarget target, bool findsTarget)
        {
            SerializedObject   asset = new SerializedObject(database);
            SerializedProperty item  = asset.FindProperty(ItemDatabaseAsset.ITEMS).GetArrayElementAtIndex(index);

            item.FindPropertyRelative(ItemEntry.EFFECT).stringValue     = effect;
            item.FindPropertyRelative(ItemEntry.TARGET).intValue        = (int)target;
            item.FindPropertyRelative(ItemEntry.FINDS_TARGET).boolValue = findsTarget;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Sets what a shop asks for one of an item, and what it gives for one.</summary>
        internal static void SetItemPrices(ItemDatabaseAsset database, int index, uint price, uint sellPrice)
        {
            SerializedObject   asset = new SerializedObject(database);
            SerializedProperty item  = asset.FindProperty(ItemDatabaseAsset.ITEMS).GetArrayElementAtIndex(index);

            item.FindPropertyRelative(ItemEntry.PRICE).uintValue      = price;
            item.FindPropertyRelative(ItemEntry.SELL_PRICE).uintValue = sellPrice;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Writes a number into one of an item's arguments, by the argument's serialized name.</summary>
        internal static void SetItemNumber(ItemDatabaseAsset database, int index, string argument, long number)
        {
            SerializedObject   asset = new SerializedObject(database);
            SerializedProperty item  = asset.FindProperty(ItemDatabaseAsset.ITEMS).GetArrayElementAtIndex(index);

            item.FindPropertyRelative(argument).FindPropertyRelative(EffectArgument.NUMBER).longValue = number;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Writes a name into one of an item's arguments, by the argument's serialized name.</summary>
        internal static void SetItemName(ItemDatabaseAsset database, int index, string argument, string name)
        {
            SerializedObject   asset = new SerializedObject(database);
            SerializedProperty item  = asset.FindProperty(ItemDatabaseAsset.ITEMS).GetArrayElementAtIndex(index);

            item.FindPropertyRelative(argument).FindPropertyRelative(EffectArgument.NAME).stringValue = name;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static void AddKind(ItemDatabaseAsset database, string name, Sprite icon)
        {
            SerializedObject   asset = new SerializedObject(database);
            SerializedProperty kinds = asset.FindProperty(ItemDatabaseAsset.KINDS);

            kinds.InsertArrayElementAtIndex(kinds.arraySize);

            SerializedProperty kind = kinds.GetArrayElementAtIndex(kinds.arraySize - 1);

            kind.FindPropertyRelative(KindEntry.NAME).stringValue          = name;
            kind.FindPropertyRelative(KindEntry.ICON).objectReferenceValue = icon;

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
