namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// One of the game's statuses as its database's file holds it: the hashes of its name and of the key of its name as the
    /// player reads it, what it stops outside a battle, and what it costs the party as it walks.
    /// </summary>
    public sealed class StatusDefinition
    {
        private readonly ulong m_Status;
        private readonly ulong m_NameKey;
        private readonly bool  m_RefusesHealing;
        private readonly bool  m_StopsCasting;
        private readonly float m_WalkSeconds;
        private readonly int   m_WalkAmount;
        private readonly int   m_WalkPercent;
        private readonly ulong m_WalkSound;

        internal StatusDefinition(ulong status, ulong nameKey, bool refusesHealing, bool stopsCasting, float walkSeconds, int walkAmount, int walkPercent, ulong walkSound)
        {
            m_Status         = status;
            m_NameKey        = nameKey;
            m_RefusesHealing = refusesHealing;
            m_StopsCasting   = stopsCasting;
            m_WalkSeconds    = walkSeconds;
            m_WalkAmount     = walkAmount;
            m_WalkPercent    = walkPercent;
            m_WalkSound      = walkSound;
        }

        /// <summary>The status's name hash, which a member's slots, a script and a cure name it by.</summary>
        public ulong Status => m_Status;

        /// <summary>The hash of the key of the status's name as the player reads it, <c>Sheet/Key</c>; 0 for none.</summary>
        public ulong NameKey => m_NameKey;

        /// <summary>Whether Core's <c>Heal</c> does nothing for a member with it.</summary>
        public bool RefusesHealing => m_RefusesHealing;

        /// <summary>Whether a member with it can cast nothing in the menu.</summary>
        public bool StopsCasting => m_StopsCasting;

        /// <summary>The seconds walked, at the player's walking speed, between one loss of HP and the next; 0 for a status that costs nothing to walk with.</summary>
        internal float WalkSeconds => m_WalkSeconds;

        /// <summary>The HP each loss takes.</summary>
        internal int WalkAmount => m_WalkAmount;

        /// <summary>The percentage of their maximum each loss takes as well.</summary>
        internal int WalkPercent => m_WalkPercent;

        /// <summary>The name hash of the sound a loss plays; 0 for none.</summary>
        internal ulong WalkSound => m_WalkSound;
    }
}
