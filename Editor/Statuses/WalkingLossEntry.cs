using System;
using RPGFramework.Core.Audio;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// What a status costs the party as the player walks: HP lost every so many seconds of walking, never below 1. An
    /// interval of 0 costs nothing.
    /// </summary>
    [Serializable]
    internal sealed class WalkingLossEntry
    {
        internal const string EVERY   = nameof(m_Every);
        internal const string AMOUNT  = nameof(m_Amount);
        internal const string PERCENT = nameof(m_Percent);
        internal const string SOUND   = nameof(m_Sound);

        [SerializeField, Tooltip("The seconds of walking between one loss and the next, running counted as the walk over the same ground; 0 to lose nothing")]
        private float m_Every;

        [SerializeField, Tooltip("The HP each loss takes")]
        private int m_Amount;

        [SerializeField, Tooltip("The percentage of their maximum HP each loss takes, added to the amount")]
        private int m_Percent;

        [SerializeField, SoundName, Tooltip("What plays with each loss; none plays nothing")]
        private ulong m_Sound;

        internal float Every => m_Every;

        internal int Amount => m_Amount;

        internal int Percent => m_Percent;

        internal ulong Sound => m_Sound;
    }
}
