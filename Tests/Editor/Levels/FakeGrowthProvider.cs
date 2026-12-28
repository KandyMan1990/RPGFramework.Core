using System;
using System.Collections.Generic;
using RPGFramework.Core.Levels;

namespace RPGFramework.Core.Tests.Levels
{
    /// <summary>Keeps each level it is told of, in order, and says one text for the level given.</summary>
    internal sealed class FakeGrowthProvider : IGrowthProvider
    {
        private readonly List<int> m_Gained;
        private readonly int       m_SpeaksAt;
        private readonly ulong     m_Text;

        internal FakeGrowthProvider(int speaksAt, ulong text)
        {
            m_Gained   = new List<int>();
            m_SpeaksAt = speaksAt;
            m_Text     = text;
        }

        internal IReadOnlyList<int> Gained => m_Gained;

        string[] IGrowthProvider.SheetNames => Array.Empty<string>();

        ulong[] IGrowthProvider.OnLevelGained(int record, int level)
        {
            m_Gained.Add(level);

            return level == m_SpeaksAt ? new[] { m_Text } : null;
        }

        Growth IGrowthProvider.AddPoints(int record, ulong points, uint amount) => default;

        uint IGrowthProvider.GetToNext(int record, ulong points) => 0;
    }
}
