using System.Collections.Generic;
using RPGFramework.Core.Store;
using Unity.Mathematics;

namespace RPGFramework.Core.Levels
{
    /// <summary>
    /// Gives experience, and with it the levels it earns: what the victory screens call, and anything else of a game's that
    /// rewards a member. How much a level takes is the <see cref="ILevelProvider" />'s and what one raises the
    /// <see cref="IGrowthProvider" />'s.
    /// </summary>
    public interface IExperienceService
    {
        /// <summary>
        /// Gives the member in a roster record experience, raising their level by each one it reaches, in order. A level is
        /// never lost. The same experience given a little at a time comes to the same.
        /// </summary>
        Growth Give(int record, uint experience);

        /// <summary>How much more experience the member needs for their next level; 0 at their last.</summary>
        uint GetToNext(int record);
    }

    internal sealed class ExperienceService : IExperienceService
    {
        private readonly ILevelStore     m_Levels;
        private readonly ILevelProvider  m_Provider;
        private readonly IGrowthProvider m_Growth;

        public ExperienceService(ILevelStore levels, ILevelProvider provider, IGrowthProvider growth)
        {
            m_Levels   = levels;
            m_Provider = provider;
            m_Growth   = growth;
        }

        Growth IExperienceService.Give(int record, uint experience)
        {
            int  first = m_Levels.GetLevel(record);
            int  last  = m_Provider.GetLastLevel(record);
            int  level = first;
            uint total = GetTotal(record, level, last);

            total += math.min(experience, uint.MaxValue - total);

            m_Levels.SetExperience(record, total);

            List<ulong> texts = null;

            while (level < last && total >= m_Provider.GetExperienceAt(record, level + 1))
            {
                level++;
                m_Levels.SetLevel(record, level);

                ulong[] said = m_Growth.OnLevelGained(record, level);

                if (said != null)
                {
                    texts ??= new List<ulong>();
                    texts.AddRange(said);
                }
            }

            return new Growth(level - first, texts?.ToArray());
        }

        uint IExperienceService.GetToNext(int record)
        {
            int level = m_Levels.GetLevel(record);
            int last  = m_Provider.GetLastLevel(record);

            if (level >= last)
            {
                return 0;
            }

            uint total = GetTotal(record, level, last);
            uint next  = m_Provider.GetExperienceAt(record, level + 1);

            // Levels made cheaper since the save was written can leave a member past their next, which the next points give.
            return next > total ? next - total : 1;
        }

        // A member who starts at a level with less experience than it takes counts as having just reached it.
        private uint GetTotal(int record, int level, int last)
        {
            uint reached = m_Provider.GetExperienceAt(record, math.min(level, last));

            return math.max(m_Levels.GetExperience(record), reached);
        }
    }
}
