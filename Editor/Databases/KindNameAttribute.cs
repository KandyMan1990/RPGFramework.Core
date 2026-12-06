using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>An entry's kind, chosen from the kinds its database declares.</summary>
    internal sealed class KindNameAttribute : PropertyAttribute
    {
        private readonly string m_Kinds;

        /// <param name="kinds">The serialized name of the database's list of kinds.</param>
        internal KindNameAttribute(string kinds)
        {
            m_Kinds = kinds;
        }

        /// <summary>The serialized name of the database's list of kinds.</summary>
        internal string Kinds => m_Kinds;
    }
}
