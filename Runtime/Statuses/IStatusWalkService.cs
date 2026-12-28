using System.Collections.Generic;
using RPGFramework.Audio;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Store;
using Unity.Mathematics;

namespace RPGFramework.Core.Statuses
{
    /// <summary>What the party's statuses cost it as it walks, a poison's HP. The module the party walks in tells it of the walk; Core binds it.</summary>
    public interface IStatusWalkService
    {
        /// <summary>
        /// Counts the player's own walk, as the seconds its ground takes at walking speed, so running makes a status no
        /// cheaper. Each party member standing with a status that costs HP loses it at every interval, never below 1 HP,
        /// with the status's sound. The reserve loses nothing.
        /// </summary>
        void Walk(float seconds);
    }

    internal sealed class StatusWalkService : IStatusWalkService
    {
        private const long PERCENT   = 100;
        private const long LAST_LEFT = 1;

        private readonly IStatusDatabase m_Database;
        private readonly IStatusStore    m_Statuses;
        private readonly IPartyStore     m_Party;
        private readonly IHitPointStore  m_HitPoints;
        private readonly ISfxPlayer      m_SfxPlayer;
        private readonly float[]         m_Walked;

        public StatusWalkService(IStatusDatabase database, IStatusStore statuses, IPartyStore party, IHitPointStore hitPoints, ISfxPlayer sfxPlayer)
        {
            m_Database  = database;
            m_Statuses  = statuses;
            m_Party     = party;
            m_HitPoints = hitPoints;
            m_SfxPlayer = sfxPlayer;
            m_Walked    = new float[database.Statuses.Count];
        }

        void IStatusWalkService.Walk(float seconds)
        {
            IReadOnlyList<StatusDefinition> statuses = m_Database.Statuses;

            for (int i = 0; i < statuses.Count; i++)
            {
                if (statuses[i].WalkSeconds > 0f)
                {
                    m_Walked[i] = Walk(statuses[i], m_Walked[i] + seconds);
                }
            }
        }

        // Gives back what was walked towards the next loss: nothing while no one has the status, so whoever is given it next
        // has a whole interval first.
        private float Walk(StatusDefinition status, float walked)
        {
            int  losses = (int)(walked / status.WalkSeconds);
            bool anyHas = false;
            bool lost   = false;

            for (int slot = 0; slot < m_Party.PartySize; slot++)
            {
                int record = m_Party.GetRecordInSlot(slot);

                if (record < 0 || m_HitPoints.GetHitPoints(record) <= 0 || !m_Statuses.HasStatus(record, status.Status))
                {
                    continue;
                }

                anyHas = true;

                if (losses > 0 && TakeHitPoints(record, status, losses))
                {
                    lost = true;
                }
            }

            if (lost && status.WalkSound != 0)
            {
                m_SfxPlayer.PlayAsync(status.WalkSound).FireAndForget();
            }

            return anyHas ? walked - losses * status.WalkSeconds : 0f;
        }

        private bool TakeHitPoints(int record, StatusDefinition status, int losses)
        {
            long hitPoints = m_HitPoints.GetHitPoints(record);
            long maximum   = m_HitPoints.GetMaxHitPoints(record);
            long loss      = losses * (status.WalkAmount + maximum * status.WalkPercent / PERCENT);
            long left      = math.max(hitPoints - loss, LAST_LEFT);

            if (left >= hitPoints)
            {
                return false;
            }

            m_HitPoints.SetHitPoints(record, (int)left);

            return true;
        }
    }
}
