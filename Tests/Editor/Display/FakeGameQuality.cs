using System;
using RPGFramework.Core.Display;

namespace RPGFramework.Core.Tests.Display
{
    /// <summary>
    /// Three levels waiting for none, one and two refreshes, Low the one in use. As Unity does, it keeps for a level the
    /// count last set in it.
    /// </summary>
    internal sealed class FakeGameQuality : IGameQuality
    {
        internal const string LOW         = "Low";
        internal const string QUALITY     = "Quality";
        internal const string PERFORMANCE = "Performance";

        private readonly string[] m_Levels;
        private readonly int[]    m_VSyncCounts;

        private int m_Level;

        internal FakeGameQuality()
        {
            m_Levels      = new[] { LOW, PERFORMANCE, QUALITY };
            m_VSyncCounts = new[] { 0, 1, 2 };
            m_Level       = 0;
            Cap           = IGameQuality.NO_CAP;
        }

        internal string Level => m_Levels[m_Level];

        internal int VSyncCount => m_VSyncCounts[m_Level];

        internal int Cap { get; private set; }

        internal void StartAt(string level)
        {
            m_Level = Array.IndexOf(m_Levels, level);
        }

        string[] IGameQuality.GetLevels() => m_Levels;

        string IGameQuality.Level => Level;

        void IGameQuality.SetLevel(string level) => StartAt(level);

        int IGameQuality.VSyncCount => VSyncCount;

        void IGameQuality.SetVSyncCount(int count) => m_VSyncCounts[m_Level] = count;

        void IGameQuality.SetCap(int framesASecond) => Cap = framesASecond;
    }
}
