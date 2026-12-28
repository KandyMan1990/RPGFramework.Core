using System;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// How much experience each level of a class takes, as an author writes it, in one of three ways. What a player reads is
    /// the numbers <see cref="ExperienceTable" /> makes of it, so no platform works out a different level.
    /// </summary>
    [Serializable]
    internal sealed class ExperienceCurve
    {
        internal const string WAY     = nameof(m_Way);
        internal const string FIRST   = nameof(m_First);
        internal const string MORE    = nameof(m_More);
        internal const string CURVE   = nameof(m_Curve);
        internal const string TOTAL   = nameof(m_Total);
        internal const string NUMBERS = nameof(m_Numbers);

        [SerializeField, Tooltip("Formula: a number and how much it grows. Drawn: a curve. Typed: a number for each level")]
        private ExperienceWay m_Way = ExperienceWay.Formula;

        [SerializeField, Tooltip("The experience it takes to go from the first level to the second")]
        private int m_First = 100;

        [SerializeField, Tooltip("How much more experience each level after that takes than the one before it; 0 for every level the same")]
        private int m_More;

        [SerializeField, Tooltip("How the experience a level takes in all rises, from the first level on the left to the last on the right. Only its shape counts")]
        private AnimationCurve m_Curve = new AnimationCurve(new Keyframe(0f, 0f, 0f, 0f), new Keyframe(1f, 1f, 2f, 2f));

        [SerializeField, Tooltip("All the experience it takes to be at the last level")]
        private uint m_Total = 100000;

        [SerializeField, Tooltip("The experience each level takes, from the second to the last, with a space or a new line between numbers. A column can be pasted from a spreadsheet")]
        private string m_Numbers;

        internal ExperienceWay Way => m_Way;

        internal int First => m_First;

        internal int More => m_More;

        internal AnimationCurve Curve => m_Curve;

        internal uint Total => m_Total;

        internal string Numbers => m_Numbers;
    }
}
