using System;
using RPGFramework.Core.Audio;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// One of the effects an item or a spell database declares: a name its entries pick and the game's code answers to,
    /// the sound it plays as it takes effect, and what it reads from an entry's two arguments.
    /// </summary>
    [Serializable]
    internal sealed class EffectEntry
    {
        internal const string NAME   = nameof(m_Name);
        internal const string SOUND  = nameof(m_Sound);
        internal const string FIRST  = nameof(m_First);
        internal const string SECOND = nameof(m_Second);

        [SerializeField, Tooltip("What the database's entries name the effect by: Heal, Revive, Battle. The game's code for it is held by its hash")]
        private string m_Name;

        [SerializeField, SoundName, Tooltip("What plays as the effect takes effect; none plays Confirm")]
        private ulong m_Sound;

        [SerializeField, Tooltip("What the effect reads from the first argument of an entry using it")]
        private EffectArgumentDeclaration m_First = new EffectArgumentDeclaration();

        [SerializeField, Tooltip("What the effect reads from the second argument of an entry using it")]
        private EffectArgumentDeclaration m_Second = new EffectArgumentDeclaration();

        internal string Name => m_Name;

        internal ulong Sound => m_Sound;

        internal EffectArgumentDeclaration First => m_First;

        internal EffectArgumentDeclaration Second => m_Second;
    }
}
