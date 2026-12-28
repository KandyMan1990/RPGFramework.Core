using RPGFramework.Core.Levels;

namespace RPGFramework.Core.Tests.Levels
{
    /// <summary>The same levels for every record: all the experience each takes, from the second to the last.</summary>
    internal sealed class FakeLevelProvider : ILevelProvider
    {
        private readonly uint[] m_Totals;

        internal FakeLevelProvider(params uint[] totals)
        {
            m_Totals = totals;
        }

        int ILevelProvider.GetLastLevel(int record) => m_Totals.Length + 1;

        uint ILevelProvider.GetExperienceAt(int record, int level) => level <= 1 ? 0 : m_Totals[level - 2];
    }
}
