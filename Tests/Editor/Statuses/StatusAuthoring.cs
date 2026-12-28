using RPGFramework.Core.Editor;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Statuses
{
    /// <summary>
    /// Status databases written as an author writes them, through the asset's serialized properties. The usual one has
    /// three: Poison, keyed and with the icon given, costing 1 HP and 2% every half second walked, with a sound; Silence,
    /// which stops casting, with no key and no icon; and Zombie, which refuses healing.
    /// </summary>
    internal static class StatusAuthoring
    {
        internal const string POISON  = "Poison";
        internal const string SILENCE = "Silence";
        internal const string ZOMBIE  = "Zombie";

        internal const string POISON_NAME = "Statuses/Poison";
        internal const string ZOMBIE_NAME = "Statuses/Zombie";

        internal const float POISON_EVERY   = 0.5f;
        internal const int   POISON_AMOUNT  = 1;
        internal const int   POISON_PERCENT = 2;
        internal const ulong POISON_SOUND   = 0x0DD;

        /// <summary>The slots a member has for statuses, more than the usual database needs.</summary>
        internal const int SLOTS = 8;

        internal static StatusDatabaseAsset Usual(Sprite icon)
        {
            StatusDatabaseAsset database = Empty();

            Add(database, POISON);
            Add(database, SILENCE);
            Add(database, ZOMBIE);

            SetText(database, 0, StatusEntry.NAME_KEY, POISON_NAME);
            SetIcon(database, 0, icon);
            SetWalking(database, 0, POISON_EVERY, POISON_AMOUNT, POISON_PERCENT, POISON_SOUND);
            SetBox(database, 1, StatusEntry.STOPS_CASTING, true);
            SetText(database, 2, StatusEntry.NAME_KEY, ZOMBIE_NAME);
            SetBox(database, 2, StatusEntry.REFUSES_HEALING, true);

            return database;
        }

        internal static StatusDatabaseAsset Empty() => ScriptableObject.CreateInstance<StatusDatabaseAsset>();

        /// <summary>Adds a status holding nothing but its name.</summary>
        internal static void Add(StatusDatabaseAsset database, string name)
        {
            SerializedObject   asset    = new SerializedObject(database);
            SerializedProperty statuses = asset.FindProperty(StatusDatabaseAsset.STATUSES);

            statuses.InsertArrayElementAtIndex(statuses.arraySize);

            SerializedProperty status = statuses.GetArrayElementAtIndex(statuses.arraySize - 1);

            status.boxedValue = new StatusEntry();
            status.FindPropertyRelative(StatusEntry.NAME).stringValue = name;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Sets one of a status's text fields, by the field's serialized name.</summary>
        internal static void SetText(StatusDatabaseAsset database, int index, string field, string value)
        {
            SerializedObject asset = new SerializedObject(database);

            Status(asset, index).FindPropertyRelative(field).stringValue = value;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Ticks one of a status's boxes or not, by the field's serialized name.</summary>
        internal static void SetBox(StatusDatabaseAsset database, int index, string field, bool value)
        {
            SerializedObject asset = new SerializedObject(database);

            Status(asset, index).FindPropertyRelative(field).boolValue = value;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Sets what a status costs as the player walks.</summary>
        internal static void SetWalking(StatusDatabaseAsset database, int index, float every, int amount, int percent, ulong sound)
        {
            SerializedObject   asset   = new SerializedObject(database);
            SerializedProperty walking = Status(asset, index).FindPropertyRelative(StatusEntry.WALKING);

            walking.FindPropertyRelative(WalkingLossEntry.EVERY).floatValue = every;
            walking.FindPropertyRelative(WalkingLossEntry.AMOUNT).intValue  = amount;
            walking.FindPropertyRelative(WalkingLossEntry.PERCENT).intValue = percent;
            walking.FindPropertyRelative(WalkingLossEntry.SOUND).ulongValue = sound;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetIcon(StatusDatabaseAsset database, int index, Sprite icon)
        {
            SerializedObject asset = new SerializedObject(database);

            Status(asset, index).FindPropertyRelative(StatusEntry.ICON).objectReferenceValue = icon;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        private static SerializedProperty Status(SerializedObject asset, int index)
        {
            return asset.FindProperty(StatusDatabaseAsset.STATUSES).GetArrayElementAtIndex(index);
        }
    }
}
