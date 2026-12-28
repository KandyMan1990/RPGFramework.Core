using Unity.Mathematics;

namespace RPGFramework.Core.Databases
{
    /// <summary>One of the game's classes, which characters name: the last level it reaches, and what each takes.</summary>
    internal sealed class ClassDefinition
    {
        private readonly uint[] m_Totals;

        /// <param name="name">The class's name's hash.</param>
        /// <param name="totals">All the experience it takes to be at each level, from the second to the last.</param>
        internal ClassDefinition(ulong name, uint[] totals)
        {
            Name     = name;
            m_Totals = totals;
        }

        internal ulong Name { get; }

        internal int LastLevel => m_Totals.Length + 1;

        /// <summary>All the experience it takes to be at a level, the last's for any past it; 0 at the first.</summary>
        internal uint GetExperienceAt(int level) => level <= 1 ? 0 : m_Totals[math.min(level, LastLevel) - 2];
    }
}
