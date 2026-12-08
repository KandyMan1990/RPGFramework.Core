using System.Text;

namespace RPGFramework.Core.Editor
{
    /// <summary>One export's outcome: its tab, and the problems that refused it, none when it ran.</summary>
    internal sealed class GameDataExportResult
    {
        private readonly string   m_Tab;
        private readonly string[] m_Problems;

        internal GameDataExportResult(string tab, string[] problems)
        {
            m_Tab      = tab;
            m_Problems = problems;
        }

        internal string Tab => m_Tab;

        internal string[] Problems => m_Problems;

        internal bool IsRefused => m_Problems.Length > 0;
    }

    /// <summary>What a run of exports did, each in the order it ran.</summary>
    internal sealed class GameDataExportReport
    {
        private readonly GameDataExportResult[] m_Results;

        internal GameDataExportReport(GameDataExportResult[] results)
        {
            m_Results = results;
        }

        internal GameDataExportResult[] Results => m_Results;

        internal int RefusedCount
        {
            get
            {
                int count = 0;

                for (int i = 0; i < m_Results.Length; i++)
                {
                    if (m_Results[i].IsRefused)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        /// <summary>A line per export, and beneath one refused, its problems.</summary>
        internal string Describe()
        {
            StringBuilder text = new StringBuilder();

            for (int i = 0; i < m_Results.Length; i++)
            {
                GameDataExportResult result = m_Results[i];

                text.Append(result.Tab).Append(result.IsRefused ? ": refused" : ": exported").Append('\n');

                string[] problems = result.Problems;

                for (int j = 0; j < problems.Length; j++)
                {
                    text.Append("  ").Append(problems[j]).Append('\n');
                }
            }

            return text.ToString();
        }
    }
}
