using RPGFramework.Core.Editor;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Levels
{
    /// <summary>Class databases written as an author writes them, through the asset's serialized properties.</summary>
    internal static class ClassAuthoring
    {
        internal static ClassDatabaseAsset Empty() => ScriptableObject.CreateInstance<ClassDatabaseAsset>();

        /// <summary>Adds a class whose levels take what a formula gives.</summary>
        internal static void AddFormula(ClassDatabaseAsset database, string name, int lastLevel, int first, int more)
        {
            SerializedObject   asset = new SerializedObject(database);
            SerializedProperty curve = Add(asset, name, lastLevel, ExperienceWay.Formula);

            curve.FindPropertyRelative(ExperienceCurve.FIRST).intValue = first;
            curve.FindPropertyRelative(ExperienceCurve.MORE).intValue  = more;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Adds a class whose levels follow a drawn curve to a total.</summary>
        internal static void AddDrawn(ClassDatabaseAsset database, string name, int lastLevel, AnimationCurve drawn, uint total)
        {
            SerializedObject   asset = new SerializedObject(database);
            SerializedProperty curve = Add(asset, name, lastLevel, ExperienceWay.Drawn);

            curve.FindPropertyRelative(ExperienceCurve.CURVE).animationCurveValue = drawn;
            curve.FindPropertyRelative(ExperienceCurve.TOTAL).uintValue           = total;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Adds a class whose levels each have a number typed.</summary>
        internal static void AddTyped(ClassDatabaseAsset database, string name, int lastLevel, string numbers)
        {
            SerializedObject   asset = new SerializedObject(database);
            SerializedProperty curve = Add(asset, name, lastLevel, ExperienceWay.Typed);

            curve.FindPropertyRelative(ExperienceCurve.NUMBERS).stringValue = numbers;

            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        private static SerializedProperty Add(SerializedObject asset, string name, int lastLevel, ExperienceWay way)
        {
            SerializedProperty classes = asset.FindProperty(ClassDatabaseAsset.CLASSES);

            classes.InsertArrayElementAtIndex(classes.arraySize);

            SerializedProperty entry = classes.GetArrayElementAtIndex(classes.arraySize - 1);

            entry.boxedValue = new ClassEntry();
            entry.FindPropertyRelative(ClassEntry.NAME).stringValue    = name;
            entry.FindPropertyRelative(ClassEntry.LAST_LEVEL).intValue = lastLevel;

            SerializedProperty curve = entry.FindPropertyRelative(ClassEntry.EXPERIENCE);

            curve.FindPropertyRelative(ExperienceCurve.WAY).intValue = (int)way;

            return curve;
        }
    }
}
