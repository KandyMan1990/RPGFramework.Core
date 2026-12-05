using System;

namespace RPGFramework.Core.Databases
{
    /// <summary>The effects a database's file declares, by their names' hashes, each with the sound it plays.</summary>
    internal sealed class DeclaredEffects
    {
        private readonly ulong[] m_Effects;
        private readonly ulong[] m_Sounds;

        internal DeclaredEffects(ulong[] effects, ulong[] sounds)
        {
            m_Effects = effects;
            m_Sounds  = sounds;
        }

        /// <summary>The name hash of the sound the effect plays; 0 for none, or an effect not declared.</summary>
        internal ulong GetSound(ulong effect)
        {
            int index = Array.IndexOf(m_Effects, effect);

            return index < 0 ? 0UL : m_Sounds[index];
        }
    }
}
