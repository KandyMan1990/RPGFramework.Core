using RPGFramework.Core.Editor;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>Effects declared on an item or a spell database, as an author declares them, through its serialized properties.</summary>
    internal static class EffectAuthoring
    {
        /// <summary>Adds an effect to the database's list of effects, by the list's serialized name.</summary>
        internal static void AddEffect(Object database, string list, string name, ulong sound, string firstLabel, EffectArgumentKind first, string secondLabel, EffectArgumentKind second)
        {
            SerializedObject   asset   = new SerializedObject(database);
            SerializedProperty effects = asset.FindProperty(list);

            effects.InsertArrayElementAtIndex(effects.arraySize);

            SerializedProperty effect = effects.GetArrayElementAtIndex(effects.arraySize - 1);

            effect.FindPropertyRelative(EffectEntry.NAME).stringValue = name;
            effect.FindPropertyRelative(EffectEntry.SOUND).ulongValue = sound;
            Declare(effect.FindPropertyRelative(EffectEntry.FIRST), firstLabel, first);
            Declare(effect.FindPropertyRelative(EffectEntry.SECOND), secondLabel, second);

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Declare(SerializedProperty declaration, string label, EffectArgumentKind kind)
        {
            declaration.FindPropertyRelative(EffectArgumentDeclaration.LABEL).stringValue = label;
            declaration.FindPropertyRelative(EffectArgumentDeclaration.KIND).intValue     = (int)kind;
        }
    }
}
