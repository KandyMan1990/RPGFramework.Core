using System;
using System.Globalization;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>The numbers a class's file holds, made from the way its author chose to write them.</summary>
    internal static class ExperienceTable
    {
        /// <summary>
        /// All the experience it takes to be at each level, from the second to the last; null, and the problem, where the
        /// curve does not say it.
        /// </summary>
        internal static uint[] Make(ExperienceCurve curve, int lastLevel, out string problem)
        {
            if (lastLevel < 1 || lastLevel > ushort.MaxValue)
            {
                problem = $"its last level is {lastLevel}, where it can be from 1 to {ushort.MaxValue}";
                return null;
            }

            long[] takes = Takes(curve, lastLevel - 1, out problem);

            return takes == null ? null : AddUp(takes, out problem);
        }

        private static long[] Takes(ExperienceCurve curve, int count, out string problem)
        {
            switch (curve.Way)
            {
                case ExperienceWay.Drawn:
                    return Drawn(curve, count, out problem);
                case ExperienceWay.Typed:
                    return Typed(curve.Numbers, count, out problem);
                default:
                    problem = null;
                    return Formula(curve, count);
            }
        }

        private static long[] Formula(ExperienceCurve curve, int count)
        {
            long[] takes = new long[count];

            for (int i = 0; i < count; i++)
            {
                takes[i] = curve.First + (long)curve.More * i;
            }

            return takes;
        }

        private static long[] Drawn(ExperienceCurve curve, int count, out string problem)
        {
            AnimationCurve drawn = curve.Curve;
            double         start = drawn.Evaluate(0f);
            double         rise  = drawn.Evaluate(1f) - start;

            if (rise <= 0)
            {
                problem = "its curve ends no higher than it starts";
                return null;
            }

            long[] takes    = new long[count];
            long   previous = 0;

            for (int i = 0; i < count; i++)
            {
                double height  = drawn.Evaluate((i + 1f) / count) - start;
                long   reached = (long)Math.Round(curve.Total * height / rise);

                takes[i] = reached - previous;
                previous = reached;
            }

            problem = null;
            return takes;
        }

        private static long[] Typed(string numbers, int count, out string problem)
        {
            string[] words = (numbers ?? string.Empty).Split((char[])null, StringSplitOptions.RemoveEmptyEntries);

            if (words.Length != count)
            {
                problem = $"it has {words.Length} numbers, where a last level of {count + 1} needs {count}: one for each level from the second";
                return null;
            }

            long[] takes = new long[count];

            for (int i = 0; i < count; i++)
            {
                if (!uint.TryParse(words[i], NumberStyles.None, CultureInfo.InvariantCulture, out uint number))
                {
                    problem = $"'{words[i]}', what level {i + 2} takes, is no whole number: write it in digits alone";
                    return null;
                }

                takes[i] = number;
            }

            problem = null;
            return takes;
        }

        private static uint[] AddUp(long[] takes, out string problem)
        {
            uint[] totals = new uint[takes.Length];
            long   total  = 0;

            for (int i = 0; i < takes.Length; i++)
            {
                if (takes[i] < 1)
                {
                    problem = $"level {i + 2} takes {takes[i]} experience, where each level takes at least 1";
                    return null;
                }

                total += takes[i];

                if (total > uint.MaxValue)
                {
                    problem = $"level {i + 2} takes more than {uint.MaxValue} experience in all, the most a member can have";
                    return null;
                }

                totals[i] = (uint)total;
            }

            problem = null;
            return totals;
        }
    }
}
