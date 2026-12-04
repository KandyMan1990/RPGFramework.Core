using System;
using RPGFramework.Core.Audio;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// One of the effects an item database declares: a name its items pick and the game's code answers to, the sound it
    /// plays as it takes effect, and what it reads from an item's two arguments.
    /// </summary>
    [Serializable]
    internal sealed class ItemEffectEntry
    {
        internal const string NAME   = nameof(m_Name);
        internal const string SOUND  = nameof(m_Sound);
        internal const string FIRST  = nameof(m_First);
        internal const string SECOND = nameof(m_Second);

        [SerializeField, Tooltip("What items name the effect by: Heal, Revive, Battle. The game's code for it is held by its hash in the game's IItemEffectDatabase")]
        private string m_Name;

        [SerializeField, SoundName, Tooltip("What plays as the effect takes effect; none plays Confirm")]
        private ulong m_Sound;

        [SerializeField, Tooltip("What the effect reads from an item's first argument")]
        private ItemArgumentDeclaration m_First = new ItemArgumentDeclaration();

        [SerializeField, Tooltip("What the effect reads from an item's second argument")]
        private ItemArgumentDeclaration m_Second = new ItemArgumentDeclaration();

        internal string Name => m_Name;

        internal ulong Sound => m_Sound;

        internal ItemArgumentDeclaration First => m_First;

        internal ItemArgumentDeclaration Second => m_Second;
    }
}
