using RPGFramework.Core.Editor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Levels
{
    /// <summary>What each level takes in all, made from a class as an author writes it, and what stops it.</summary>
    internal static class Curves
    {
        internal static uint[] Formula(int lastLevel, int first, int more, out string problem)
        {
            ClassDatabaseAsset database = ClassAuthoring.Empty();

            ClassAuthoring.AddFormula(database, "Warrior", lastLevel, first, more);

            return Make(database, out problem);
        }

        internal static uint[] Drawn(int lastLevel, AnimationCurve curve, uint total, out string problem)
        {
            ClassDatabaseAsset database = ClassAuthoring.Empty();

            ClassAuthoring.AddDrawn(database, "Warrior", lastLevel, curve, total);

            return Make(database, out problem);
        }

        internal static uint[] Typed(int lastLevel, string numbers, out string problem)
        {
            ClassDatabaseAsset database = ClassAuthoring.Empty();

            ClassAuthoring.AddTyped(database, "Warrior", lastLevel, numbers);

            return Make(database, out problem);
        }

        private static uint[] Make(ClassDatabaseAsset database, out string problem)
        {
            ClassEntry entry  = database.Classes[0];
            uint[]     totals = ExperienceTable.Make(entry.Experience, entry.LastLevel, out problem);

            Object.DestroyImmediate(database);

            return totals;
        }
    }
}
