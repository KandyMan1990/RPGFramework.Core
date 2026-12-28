using System;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>One of the game's classes as an author writes it: the name characters name it by, its last level, and what each level takes.</summary>
    [Serializable]
    internal sealed class ClassEntry
    {
        internal const string NAME       = nameof(m_Name);
        internal const string LAST_LEVEL = nameof(m_LastLevel);
        internal const string EXPERIENCE = nameof(m_Experience);

        [SerializeField, Tooltip("What a character's entry names the class by: Warrior, Healer")]
        private string m_Name;

        [SerializeField, Tooltip("The highest level someone of the class can reach")]
        private int m_LastLevel = 99;

        [SerializeField, Tooltip("How much experience each level takes")]
        private ExperienceCurve m_Experience = new ExperienceCurve();

        internal string Name => m_Name;

        internal int LastLevel => m_LastLevel;

        internal ExperienceCurve Experience => m_Experience;
    }
}
