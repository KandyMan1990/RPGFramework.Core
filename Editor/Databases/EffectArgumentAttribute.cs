using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>One of an entry's arguments, drawn as its effect declares it: a number, a name, a yes or no, a status, or hidden.</summary>
    internal sealed class EffectArgumentAttribute : PropertyAttribute
    {
        private readonly string m_Effects;
        private readonly string m_Effect;
        private readonly int    m_Place;

        /// <param name="effects">The serialized name of the database's list of effects.</param>
        /// <param name="effect">The serialized name of the entry's field naming its effect.</param>
        /// <param name="place">Which argument it is: 0 the first, 1 the second.</param>
        internal EffectArgumentAttribute(string effects, string effect, int place)
        {
            m_Effects = effects;
            m_Effect  = effect;
            m_Place   = place;
        }

        /// <summary>The serialized name of the database's list of effects.</summary>
        internal string Effects => m_Effects;

        /// <summary>The serialized name of the entry's field naming its effect.</summary>
        internal string Effect => m_Effect;

        /// <summary>Which argument it is: 0 the first, 1 the second.</summary>
        internal int Place => m_Place;
    }
}
