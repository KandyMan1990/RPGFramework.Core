using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>One of an item's arguments, drawn as its effect declares it: a number, a name, or hidden.</summary>
    internal sealed class ItemArgumentAttribute : PropertyAttribute
    {
        private readonly int m_Place;

        /// <param name="place">Which argument it is: 0 the first, 1 the second.</param>
        internal ItemArgumentAttribute(int place)
        {
            m_Place = place;
        }

        /// <summary>Which argument it is: 0 the first, 1 the second.</summary>
        internal int Place => m_Place;
    }
}
