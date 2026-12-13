using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>
    /// Spell databases written as an author writes them, through the asset's serialized properties. The usual one has
    /// Heal, with its sound, an Amount and a Percent, and three spells: Mend, healing one member 50 in the menu and in
    /// battle, Soothe, healing all of them 20 in the menu, their keys in two sheets, and Ember, a battle's with no effect
    /// of its own and no description.
    /// </summary>
    internal static class SpellAuthoring
    {
        internal const string MEND   = "Mend";
        internal const string SOOTHE = "Soothe";
        internal const string EMBER  = "Ember";

        internal const string MEND_NAME          = "Magic/Mend";
        internal const string MEND_DESCRIPTION   = "Magic/MendHelp";
        internal const string SOOTHE_NAME        = "Spells/Soothe";
        internal const string SOOTHE_DESCRIPTION = "Spells/SootheHelp";
        internal const string EMBER_NAME         = "Magic/Ember";

        internal const string HEAL    = "Heal";
        internal const string AMOUNT  = "Amount";
        internal const string PERCENT = "Percent";

        internal const ulong HEAL_SOUND    = 0x5EA1;
        internal const long  MEND_AMOUNT   = 50;
        internal const long  SOOTHE_AMOUNT = 20;

        internal const int MEND_SPELL   = 0;
        internal const int SOOTHE_SPELL = 1;
        internal const int EMBER_SPELL  = 2;

        internal static SpellDatabaseAsset Usual()
        {
            SpellDatabaseAsset database = ScriptableObject.CreateInstance<SpellDatabaseAsset>();

            AddEffect(database, HEAL, HEAL_SOUND, AMOUNT, EffectArgumentKind.Number, PERCENT, EffectArgumentKind.Number);

            AddSpell(database, MEND, MEND_NAME, MEND_DESCRIPTION, true, true);
            AddSpell(database, SOOTHE, SOOTHE_NAME, SOOTHE_DESCRIPTION, true, false);
            AddSpell(database, EMBER, EMBER_NAME, string.Empty, false, true);

            SetSpellEffect(database, MEND_SPELL, HEAL, ItemTarget.One, false);
            SetSpellNumber(database, MEND_SPELL, SpellEntry.FIRST_ARGUMENT, MEND_AMOUNT);
            SetSpellEffect(database, SOOTHE_SPELL, HEAL, ItemTarget.All, false);
            SetSpellNumber(database, SOOTHE_SPELL, SpellEntry.FIRST_ARGUMENT, SOOTHE_AMOUNT);

            return database;
        }

        internal static void AddEffect(SpellDatabaseAsset database, string name, ulong sound, string firstLabel, EffectArgumentKind first, string secondLabel, EffectArgumentKind second)
        {
            EffectAuthoring.AddEffect(database, SpellDatabaseAsset.EFFECTS, name, sound, firstLabel, first, secondLabel, second);
        }

        internal static void AddSpell(SpellDatabaseAsset database, string name, string nameKey, string descriptionKey, bool usableInMenu, bool usableInBattle)
        {
            SerializedObject   asset  = new SerializedObject(database);
            SerializedProperty spells = asset.FindProperty(SpellDatabaseAsset.SPELLS);

            spells.InsertArrayElementAtIndex(spells.arraySize);

            SerializedProperty spell = spells.GetArrayElementAtIndex(spells.arraySize - 1);

            spell.FindPropertyRelative(SpellEntry.NAME).stringValue            = name;
            spell.FindPropertyRelative(SpellEntry.NAME_KEY).stringValue        = nameKey;
            spell.FindPropertyRelative(SpellEntry.DESCRIPTION_KEY).stringValue = descriptionKey;
            spell.FindPropertyRelative(SpellEntry.USABLE_IN_MENU).boolValue    = usableInMenu;
            spell.FindPropertyRelative(SpellEntry.USABLE_IN_BATTLE).boolValue  = usableInBattle;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Sets a spell's effect, whom it is cast on, and whether choosing whom finds a member it would change.</summary>
        internal static void SetSpellEffect(SpellDatabaseAsset database, int index, string effect, ItemTarget target, bool findsTarget)
        {
            SerializedObject   asset = new SerializedObject(database);
            SerializedProperty spell = Spell(asset, index);

            spell.FindPropertyRelative(SpellEntry.EFFECT).stringValue     = effect;
            spell.FindPropertyRelative(SpellEntry.TARGET).intValue        = (int)target;
            spell.FindPropertyRelative(SpellEntry.FINDS_TARGET).boolValue = findsTarget;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Writes a number into one of a spell's arguments, by the argument's serialized name.</summary>
        internal static void SetSpellPrices(SpellDatabaseAsset database, int index, uint price, uint sellPrice)
        {
            SerializedObject   asset = new SerializedObject(database);
            SerializedProperty spell = Spell(asset, index);

            spell.FindPropertyRelative(SpellEntry.PRICE).uintValue      = price;
            spell.FindPropertyRelative(SpellEntry.SELL_PRICE).uintValue = sellPrice;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static void SetSpellNumber(SpellDatabaseAsset database, int index, string argument, long number)
        {
            SerializedObject asset = new SerializedObject(database);

            Spell(asset, index).FindPropertyRelative(argument).FindPropertyRelative(EffectArgument.NUMBER).longValue = number;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Writes a name into one of a spell's arguments, by the argument's serialized name.</summary>
        internal static void SetSpellName(SpellDatabaseAsset database, int index, string argument, string name)
        {
            SerializedObject asset = new SerializedObject(database);

            Spell(asset, index).FindPropertyRelative(argument).FindPropertyRelative(EffectArgument.NAME).stringValue = name;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Sets one of a spell's text fields, by the field's serialized name.</summary>
        internal static void SetSpellText(SpellDatabaseAsset database, int index, string field, string value)
        {
            SerializedObject asset = new SerializedObject(database);

            Spell(asset, index).FindPropertyRelative(field).stringValue = value;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Sets the sound of one of the database's effects.</summary>
        internal static void SetEffectSound(SpellDatabaseAsset database, int index, ulong sound)
        {
            SerializedObject   asset  = new SerializedObject(database);
            SerializedProperty effect = asset.FindProperty(SpellDatabaseAsset.EFFECTS).GetArrayElementAtIndex(index);

            effect.FindPropertyRelative(EffectEntry.SOUND).ulongValue = sound;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        private static SerializedProperty Spell(SerializedObject asset, int index)
        {
            return asset.FindProperty(SpellDatabaseAsset.SPELLS).GetArrayElementAtIndex(index);
        }
    }
}
