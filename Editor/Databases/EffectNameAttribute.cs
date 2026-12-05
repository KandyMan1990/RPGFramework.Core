using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>An entry's effect, chosen from the effects its database declares, or none.</summary>
    internal sealed class EffectNameAttribute : PropertyAttribute
    {
        private readonly string m_Effects;

        /// <param name="effects">The serialized name of the database's list of effects.</param>
        internal EffectNameAttribute(string effects)
        {
            m_Effects = effects;
        }

        /// <summary>The serialized name of the database's list of effects.</summary>
        internal string Effects => m_Effects;
    }
}
