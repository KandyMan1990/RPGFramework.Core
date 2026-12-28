using RPGFramework.Core.Databases;
using RPGFramework.Core.Statuses;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Dialogue;
using RPGFramework.Core.Tests.Items;

namespace RPGFramework.Core.Tests.Statuses
{
    /// <summary>
    /// A party walking: the leader, two more and an empty slot, with one in the reserve, each at the HP given of 200, and
    /// the one status given.
    /// </summary>
    internal sealed class PartyWalk
    {
        internal const int LEADER  = 0;
        internal const int SECOND  = 1;
        internal const int THIRD   = 2;
        internal const int RESERVE = 3;

        internal const ulong SOUND = 0x0E;

        private const int MAXIMUM = 200;

        private readonly FakeHitPointStore  m_HitPoints;
        private readonly FakeSfxPlayer      m_Sounds;
        private readonly IStatusStore       m_Statuses;
        private readonly IStatusWalkService m_Service;
        private readonly ulong              m_Status;

        internal PartyWalk(StatusDefinition status, params int[] hitPoints)
        {
            int[] maxima = new int[hitPoints.Length];

            for (int i = 0; i < maxima.Length; i++)
            {
                maxima[i] = MAXIMUM;
            }

            IStatusDatabase database = new FakeStatusDatabase(status);

            m_Status    = status.Status;
            m_HitPoints = new FakeHitPointStore(hitPoints, maxima);
            m_Sounds    = new FakeSfxPlayer();
            m_Statuses  = new StatusRoster().Store(database);
            m_Service   = new StatusWalkService(database, m_Statuses, new FakeParty(LEADER, SECOND, THIRD, -1), m_HitPoints, m_Sounds);
        }

        internal int SoundsPlayed => m_Sounds.Played.Count;

        /// <summary>A poison costing this much every half second walked, with a sound.</summary>
        internal static StatusDefinition Poison(int amount, int percent)
        {
            return new StatusDefinition(FakeStatusDatabase.POISON, 0, false, false, 0.5f, amount, percent, SOUND);
        }

        internal PartyWalk Give(int record)
        {
            m_Statuses.SetStatus(record, m_Status, true);

            return this;
        }

        internal void Cure(int record)
        {
            m_Statuses.SetStatus(record, m_Status, false);
        }

        internal int HitPoints(int record) => m_HitPoints.HitPoints(record);

        /// <summary>Walks for this long in frames of a sixteenth of a second, which add up exactly.</summary>
        internal void Walk(float seconds)
        {
            for (float walked = 0f; walked < seconds; walked += 0.0625f)
            {
                m_Service.Walk(0.0625f);
            }
        }

        internal void WalkInOneFrame(float seconds)
        {
            m_Service.Walk(seconds);
        }
    }
}
